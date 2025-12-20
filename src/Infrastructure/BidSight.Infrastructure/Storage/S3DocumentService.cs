using Amazon.S3;
using Amazon.S3.Model;
using BidSight.Application.Storage;
using Microsoft.Extensions.Configuration;

namespace BidSight.Infrastructure.Storage;

public class S3DocumentService(IAmazonS3 s3Client, IConfiguration configuration) : IS3DocumentService
{
    public async Task<string> GetDocumentAsync(string documentId)
    {
        var request = new GetObjectRequest
        {
            BucketName = configuration["S3:BucketName"],
            Key =  $"{documentId}.xml"
        };

        try
        {
            using var response = await s3Client.GetObjectAsync(request);
        
            using var reader = new StreamReader(response.ResponseStream);
            var xmlContent = await reader.ReadToEndAsync();
            
            return xmlContent;
        }
        catch (Exception e)
        {
            return null;
        }
    }
}