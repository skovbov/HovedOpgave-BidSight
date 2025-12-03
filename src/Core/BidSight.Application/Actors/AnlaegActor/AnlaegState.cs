namespace BidSight.Application.Actors.AnleagActor;

public class AnlaegState
{
    private readonly HashSet<string> _processedDocumentIds = new();
    public bool HasProcessedDocument(string documentId) => _processedDocumentIds.Contains(documentId);
    
    public AnlaegState Apply(DocumentProcessedByAnlaeg processDocument)
    {
        _processedDocumentIds.Add(processDocument.DocumentId);
        return this;
    }
    
}