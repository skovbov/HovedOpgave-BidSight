namespace BidSight.Application.Storage;

public interface IS3DocumentService
{
    Task<string> GetDocumentAsync(string documentId);
}