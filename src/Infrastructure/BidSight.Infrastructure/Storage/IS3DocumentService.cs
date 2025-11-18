namespace BidSight.Infrastructure.Storage;

public interface IS3DocumentService
{
    Task<DocumentResult> GetDocumentAsync(string documentId);
}

public record DocumentResult
{
    public string DocumentId { get; init; } = string.Empty;
}