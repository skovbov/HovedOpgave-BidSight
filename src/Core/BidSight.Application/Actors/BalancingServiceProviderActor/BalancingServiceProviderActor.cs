using Akka.Actor;
using Akka.Persistence;
using BidSight.Application.Actors.AnleagActor;

namespace BidSight.Application.Actors.AktoerActor;

public class BalancingServiceProviderActor : ReceivePersistentActor
{
    private readonly string _aktoerId;
    private BalancingServiceProviderState _state = new();
    
    public override string PersistenceId => $"BalancingSerivceProvider-{_aktoerId}";
    public BalancingServiceProviderActor(string aktoerId)
    {
        _aktoerId = aktoerId;
        
        Command<ProcessDocumentForBSP>(cmd => HandleProcessDocumentForBSP(cmd));
        Recover<DocumentProcessedByBSP>(evt => _state = _state.Apply(evt));
    }

    private void HandleProcessDocumentForBSP(ProcessDocumentForBSP cmd)
    {
        if (_state.HasProcessedDocument(cmd.DocumentId))
            return;

        var evt = new DocumentProcessedByBSP(
            AktoerId: cmd.Content.AktorId,
            DocumentId: cmd.DocumentId,
            ProcessedAt: DateTimeOffset.Now);

        List<string> anlaegIds = new();
        // TODO FIND ALLE ANLÆGS ID I DOKUMENT MÅSKE PÅ TIDLIGERE NIVEAU OG SEND LISTE AF IDS MED TIL DEN HER ACTOR???
                
        Persist(evt, persisted =>
        {
            _state = _state.Apply(persisted);
                
            // foreach(var anlaegId in anlaegIds)
            // {
            //     var anlaegActor = GetOrCreateAnlaegActor(anlaegId);
            //     anlaegActor.Tell(persisted);
            // }
        });
    }
    
    private IActorRef GetOrCreateBSRActor(string anlaegId)
    {
        var childName = $"BalancingServiceResource-{anlaegId}";
        var child = Context.Child(childName);
        
        if (child.IsNobody())
        {
            var props = Props.Create(() => new BalancingServiceResourceActor(anlaegId));
            child = Context.ActorOf(props, childName);
        }
        
        return  child; 
    }
}