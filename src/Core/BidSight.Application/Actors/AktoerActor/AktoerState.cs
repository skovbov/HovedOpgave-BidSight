namespace BidSight.Application.Actors.AktoerActor;

public class AktoerState
{
    private readonly HashSet<string> _processedDocuments = new();
    public bool HasProcessedDocument(string documentId) => _processedDocuments.Contains(documentId);
    
    public AktoerState Apply(DocumentProcessedByAktoer processDocument)
    {
        _processedDocuments.Add(processDocument.DocumentId);
        return this;
    }
}