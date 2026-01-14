using BidSight.Application.Actors.BalancingServiceProviderActors.Commands;

namespace BidSight.Application.Actors.BalancingServiceProviderActors;

public class BalancingServiceProviderState
{
    private readonly HashSet<string> _processedDocuments = new();
    public bool HasProcessedDocument(string documentId) => _processedDocuments.Contains(documentId);
    
    public void Apply(DocumentProcessed processDocument)
    {
        _processedDocuments.Add(processDocument.DocumentId);
    }
}