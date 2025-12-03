using Akka.Persistence;

namespace BidSight.Application.Actors.AnleagActor;

public class AnlaegActor : ReceivePersistentActor
{
    private readonly  string _anlaegId;
    private AnlaegState _state = new();
    
    public override string PersistenceId => $"AnlaegActor-{_anlaegId}";
    public AnlaegActor(string anlaegId)
    {
        _anlaegId = anlaegId;
        
        Command<ProcessDocumentForAnlaeg>(cmd =>
        {
            if (_state.HasProcessedDocument(cmd.DocumentId))
                return;
            
            // TODO KALD EKSTERNT API FOR AT BERIGE DATA MED LOKATION
            var evt = new DocumentProcessedByAnlaeg(
                AnlaegId: anlaegId,
                AktoerId: cmd.AktoerId,
                DocumentId: cmd.DocumentId,
                ProcessedAt: DateTimeOffset.Now);

            Persist(evt, persisted =>
            {
                _state = _state.Apply(persisted);
            });
        });

        Recover<DocumentProcessedByAnlaeg>(evt =>
            _state = _state.Apply(evt));
    }
}

