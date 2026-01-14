using FluentResults;

namespace BidSight.Application.Storage;

public interface IS3DocumentService
{
    Task<Result<string>> GetDocumentAsync(string documentId);
}