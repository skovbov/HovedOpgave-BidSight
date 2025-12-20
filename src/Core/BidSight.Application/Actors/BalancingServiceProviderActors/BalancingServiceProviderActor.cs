using Akka.Actor;
using Akka.Persistence;
using Akka.Persistence.Journal;
using BidSight.Application.Actors.BalancingServiceProviderActors.Commands;
using BidSight.Application.Actors.BalancingServiceResourceActors;

namespace BidSight.Application.Actors.BalancingServiceProviderActors;

public class BalancingServiceProviderActor : ReceivePersistentActor
{
    private readonly string _providerId;
    private BalancingServiceProviderState _state = new();
    
    public override string PersistenceId => $"BalancingServiceProvider-{_providerId}";
    private static readonly string[] EventTags = { "provider-event" };
    public BalancingServiceProviderActor(string providerId)
    {
        _providerId = providerId;
        
        Command<ProcessDocument>(cmd => HandleProcessDocument(cmd));
        Recover<DocumentProcessed>(evt => _state = _state.Apply(evt));
    }

    private void HandleProcessDocument(ProcessDocument cmd)
    {
        if (_state.HasProcessedDocument(cmd.DocumentId))
            return;

        var evtToPersist = new DocumentProcessed(
            ProviderId: cmd.Document.SenderMarketParticipantId,
            DocumentId: cmd.DocumentId,
            ProcessedAt: DateTimeOffset.Now);
                
        PersistAll(new[] { new Tagged(evtToPersist, EventTags)}, persistedEvt =>
        {
            if (persistedEvt is var tagged && tagged.Payload is DocumentProcessed docEvt)
            {
                _state = _state.Apply(docEvt);
            }
                
            foreach(var bid in cmd.Document.Bids)
            {
                var ressourceIds = bid.RessourceId
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(r => r.Trim())
                    .ToList();
                
                foreach (var ressourceId in ressourceIds)
                {
                    var childActor = BalancingServiceResourceActor.GetOrCreateActor(Context, bid.RessourceId);
                
                    childActor.Tell(new BalancingServiceResourceActors.Commands.ProcessDocument(
                        cmd.DocumentId,
                        cmd.Document.SenderMarketParticipantId,
                        bid));
                }
            }
        });
    }
    
    public static IActorRef GetOrCreateActor(IUntypedActorContext context, string providerId)
    {
        var actorName = $"BalancingServiceProvider-{providerId}";
        var child = context.Child(actorName);

        if (child.IsNobody())
        {
            var props = Props.Create(() => new BalancingServiceProviderActor(providerId));
            child =  context.ActorOf(props, actorName);
        }
        
        return child;
    }
}