namespace BidSight.Application.Actors.AnleagActor;

public class BalancingServiceResourceState
{
    private readonly HashSet<string> _processedDocumentIds = new();
    public bool HasProcessedDocument(string documentId) => _processedDocumentIds.Contains(documentId);
    
    public BalancingServiceResourceState Apply(DocumentProcessedByBSR processDocument)
    {
        _processedDocumentIds.Add(processDocument.DocumentId);
        return this;
    }
}