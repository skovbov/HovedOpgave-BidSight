using Akka.Persistence;

namespace BidSight.Application.Actors.AnleagActor;

public class BalancingServiceResourceActor : ReceivePersistentActor
{
    private readonly  string _anlaegId;
    private BalancingServiceResourceState _state = new();
    
    public override string PersistenceId => $"BalancingServiceResource-{_anlaegId}";
    public BalancingServiceResourceActor(string anlaegId)
    {
        _anlaegId = anlaegId;
        
        Command<ProcessDocumentForBSR>(cmd => HandleProcessDocumentForBSR(cmd));

        Recover<DocumentProcessedByBSR>(evt => _state = _state.Apply(evt));
    }

    private void HandleProcessDocumentForBSR(ProcessDocumentForBSR cmd)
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
}

