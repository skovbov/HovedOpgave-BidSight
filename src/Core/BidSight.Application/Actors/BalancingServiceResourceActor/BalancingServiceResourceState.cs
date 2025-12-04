using BidSight.Application.Actors.BalancingServiceResourceActor.Commands;

namespace BidSight.Application.Actors.BalancingServiceResourceActor;

public class BalancingServiceResourceState
{
    private readonly HashSet<string> _processedDocumentIds = new();
    public bool HasProcessedDocument(string documentId) => _processedDocumentIds.Contains(documentId);
    
    public BalancingServiceResourceState Apply(DocumentProcessed processDocument)
    {
        _processedDocumentIds.Add(processDocument.DocumentId);
        return this;
    }
}