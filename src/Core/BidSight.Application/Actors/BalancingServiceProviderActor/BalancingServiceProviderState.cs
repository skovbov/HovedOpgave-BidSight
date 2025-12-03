namespace BidSight.Application.Actors.AktoerActor;

public class BalancingServiceProviderState
{
    private readonly HashSet<string> _processedDocuments = new();
    public bool HasProcessedDocument(string documentId) => _processedDocuments.Contains(documentId);
    
    public BalancingServiceProviderState Apply(DocumentProcessedByBSP processDocument)
    {
        _processedDocuments.Add(processDocument.DocumentId);
        return this;
    }
}