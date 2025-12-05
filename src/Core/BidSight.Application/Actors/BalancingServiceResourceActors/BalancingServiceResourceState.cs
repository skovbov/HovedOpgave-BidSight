using BidSight.Application.Actors.BalancingServiceResourceActors.Commands;

namespace BidSight.Application.Actors.BalancingServiceResourceActors;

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