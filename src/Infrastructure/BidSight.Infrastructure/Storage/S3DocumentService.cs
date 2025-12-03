using Amazon.S3;
using Amazon.S3.Model;
using BidSight.Application.Storage;
using Microsoft.Extensions.Configuration;

namespace BidSight.Infrastructure.Storage;

public class S3DocumentService(IAmazonS3 s3Client, IConfiguration configuration) : IS3DocumentService
{
    public async Task<DocumentResult> GetDocumentAsync(string documentId)
    {
        var request = new GetObjectRequest
        {
            BucketName = configuration["AWS:S3:BucketName"],
            Key = documentId
        };
        
        using var response = await s3Client.GetObjectAsync(request);
        
        using var memoryStream = new MemoryStream();
        await response.ResponseStream.CopyToAsync(memoryStream);

        var result = new DocumentResult
        {
            DocumentId = documentId
        };
        
        return result;
    }
}