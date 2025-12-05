using Akka.Actor;
using Akka.Persistence;
using BidSight.Application.Actors.BalancingServiceProviderActors.Commands;

namespace BidSight.Application.Actors.BalancingServiceProviderActors;

public class BalancingServiceProviderActor : ReceivePersistentActor
{
    private readonly string _providerId;
    private BalancingServiceProviderState _state = new();
    
    public override string PersistenceId => $"BalancingSerivceProvider-{_providerId}";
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
            ProviderId: cmd.Content.ProviderId,
            DocumentId: cmd.DocumentId,
            ProcessedAt: DateTimeOffset.Now);

        List<string> ressourceIds = new();
        // TODO FIND ALLE ANLÆGS ID I DOKUMENT MÅSKE PÅ TIDLIGERE NIVEAU OG SEND LISTE AF IDS MED TIL DEN HER ACTOR???
                
        Persist(evtToPersist, persistedEvt =>
        {
            _state = _state.Apply(persistedEvt);
                
            // foreach(var ressourceId in ressourceIds)
            // {
            //     // TODO GetorCreate Ressource actors
            // }
        });
    }
    
    public static IActorRef GetOrCreateActor(IUntypedActorContext context, string providerId)
    {
        var actorName = $"BalancingSerivceProvider-{providerId}";
        var child = context.Child(actorName);

        if (child.IsNobody())
        {
            var props = Props.Create(() => new BalancingServiceProviderActor(providerId));
            child =  context.ActorOf(props, actorName);
        }
        
        return child;
    }
}