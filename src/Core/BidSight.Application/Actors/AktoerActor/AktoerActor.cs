using Akka.Actor;
using Akka.Persistence;
using BidSight.Application.Actors.AnleagActor;

namespace BidSight.Application.Actors.AktoerActor;

public class AktoerActor : ReceivePersistentActor
{
    private readonly string _aktoerId;
    private AktoerState _state = new();
    
    public override string PersistenceId => $"AktoerActor-{_aktoerId}";
    public AktoerActor(string aktoerId)
    {
        _aktoerId = aktoerId;
        
        Command<ProcessDocumentForAktoer>(cmd =>
        {
            if (_state.HasProcessedDocument(cmd.DocumentId))
                return;

            var evt = new DocumentProcessedByAktoer(
                AktoerId: aktoerId,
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
        });
        
        Recover<DocumentProcessedByAktoer>(evt => 
            _state = _state.Apply(evt));
    }
    
    private IActorRef GetOrCreateAnlaegActor(string anlaegId)
    {
        var childName = $"AnlaegActor-{anlaegId}";
        var child = Context.Child(childName);
        
        if (child.IsNobody())
        {
            var props = Props.Create(() => new AnlaegActor(anlaegId));
            child = Context.ActorOf(props, childName);
        }
        
        return  child; 
    }
}