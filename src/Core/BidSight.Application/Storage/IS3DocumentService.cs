namespace BidSight.Application.Storage;

public interface IS3DocumentService
{
    Task<DocumentResult> GetDocumentAsync(string documentId);
}

public record DocumentResult
{
    public string DocumentId { get; init; } = string.Empty;
    public string ProviderId { get; set; }
}