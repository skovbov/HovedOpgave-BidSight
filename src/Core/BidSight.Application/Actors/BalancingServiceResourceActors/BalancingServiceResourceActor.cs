using Akka.Actor;
using Akka.Persistence;
using BidSight.Application.Actors.BalancingServiceResourceActors.Commands;

namespace BidSight.Application.Actors.BalancingServiceResourceActors;

public class BalancingServiceResourceActor : ReceivePersistentActor
{
    private readonly  string _resourceId;
    private BalancingServiceResourceState _state = new();
    
    public override string PersistenceId => $"BalancingServiceResource-{_resourceId}";
    public BalancingServiceResourceActor(string resourceId)
    {
        _resourceId = resourceId;
        
        Command<ProcessDocument>(cmd => HandleProcessDocument(cmd));
        Recover<DocumentProcessed>(evt => _state = _state.Apply(evt));
    }

    private void HandleProcessDocument(ProcessDocument cmd)
    {
        if (_state.HasProcessedDocument(cmd.DocumentId))
            return;
            
        // TODO KALD EKSTERNT API FOR AT BERIGE DATA MED LOKATION
        // var evt = new DocumentProcessedByBSR(
        //     AnlaegId: cmd.AnlaegId,
        //     AktoerId: cmd.AktoerId,
        //     DocumentId: cmd.DocumentId,
        //     ProcessedAt: DateTimeOffset.Now);
        //
        // Persist(evt, persisted =>
        // {
        //     _state = _state.Apply(persisted);
        // });
    }
    
    private static IActorRef GetOrCreateActor(IUntypedActorContext context, string resourceId)
    {
        var childName = $"BalancingServiceResource-{resourceId}";
        var child = context.Child(childName);
        
        if (child.IsNobody())
        {
            var props = Props.Create(() => new BalancingServiceResourceActor(resourceId));
            child = context.ActorOf(props, childName);
        }
        
        return  child; 
    }
}