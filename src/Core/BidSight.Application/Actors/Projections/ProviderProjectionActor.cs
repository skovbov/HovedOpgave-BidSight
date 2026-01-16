using Akka.Actor;
using Akka.Event;
using Akka.Persistence;
using Akka.Persistence.Query;
using Akka.Persistence.Sql.Query;
using Akka.Streams;
using Akka.Streams.Dsl;
using BidSight.Application.Actors.BalancingServiceProviderActors.Commands;
using BidSight.Application.Actors.Projections.Commands;
using BidSight.Application.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace BidSight.Application.Actors.Projections;

public class ProviderProjectionActor : ReceivePersistentActor
{
    public override string PersistenceId => "provider-projection";
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILoggingAdapter _log;
    private ProjectionState CurrentState { get; set; }
    
    public ProviderProjectionActor(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
        _log = Context.GetLogger();
        CurrentState = new ProjectionState(Offset.NoOffset());
        
        SetupRecovery();
        SetupCommands();
    }

    private void SetupRecovery()
    {
        Recover<ProjectionState>(state =>
        {
            CurrentState = state;
        });
        
        Recover<SnapshotOffer>(offer =>
        {
            if (offer.Snapshot is ProjectionState state)
            {
                CurrentState = state;
            }
        });
    }

    protected override void OnReplaySuccess()
    {
        var readJournal = PersistenceQuery
            .Get(Context.System)
            .ReadJournalFor<SqlReadJournal>(SqlReadJournal.Identifier);

        var self = Self;
        
        var sink = Sink.ActorRefWithAck<EventEnvelope>(self,
            onInitMessage: new ProjectionStarting(),
            ackMessage: new ProjectionAck(),
            onCompleteMessage: new ProjectionCompleted(),
            onFailureMessage: ex => new ProjectionFailed(ex)
        );

        readJournal
            .EventsByTag("provider-event", CurrentState.LastOffset)
            .RunWith(sink, Context.Materializer());
    }

    private void SetupCommands()
    {
        CommandAsync<EventEnvelope>(async envelope =>
        {
            _log.Info("Received envelope at offset {0}", envelope.Offset);
            
            if (envelope.Event is not DocumentProcessed evt)
            {
                _log.Warning("Event is not DocumentProcessed");
                Sender.Tell(new ProjectionAck());
                return;
            }

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<IProviderRepository>();
                
                _log.Info($"Projecting to database...");
                repo.ProjectProviderEvent(evt);
                repo.SaveChanges();
                _log.Info("Projection completed");
                
                PersistAndAck(envelope.Offset, evt);
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Failed to project event");
                throw;
            }
        });

        Command<ProjectionStarting>(_ =>
        {
            _log.Info("Projection starting from offset: {0}", CurrentState.LastOffset);
            Sender.Tell(new ProjectionAck());
        });

        Command<ProjectionCompleted>(_ =>
        {
            _log.Info("Projection completed at offset: {0}", CurrentState.LastOffset);
        });

        Command<ProjectionFailed>(failed =>
        {
            _log.Error(failed.Cause, "Projection failed");
        });
        
        Command<SaveSnapshotSuccess>(success =>
        {
            DeleteMessages(success.Metadata.SequenceNr);
            DeleteSnapshots(new SnapshotSelectionCriteria(success.Metadata.SequenceNr - 1));
        });
    }

    private void PersistAndAck(Offset currentOffset, DocumentProcessed evt)
    {
        var nextState = new ProjectionState(currentOffset);
        
        Persist(nextState, state =>
        {
            CurrentState = state;
            _log.Info("Projection updated to offset: {0}", currentOffset);
            
            Sender.Tell(new ProjectionAck());
            
            if (LastSequenceNr % 10 == 0)
            {
                SaveSnapshot(CurrentState);
            }
        });
    }
}
