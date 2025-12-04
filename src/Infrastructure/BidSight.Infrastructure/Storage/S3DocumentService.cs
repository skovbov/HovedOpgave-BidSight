using System.Xml.Linq;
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
            BucketName = configuration["S3:BucketName"],
            Key = documentId
        };
        
        using var response = await s3Client.GetObjectAsync(request);
        
        using var reader = new StreamReader(response.ResponseStream);
        var xmlContent = await reader.ReadToEndAsync();

        // TODO FJERN DETTE IGEN, KUN TIL TEST OG LAV DET PÅ EN ORDENLIG MÅDE
        // Venter på rigtig dokument, før jeg laver det her
        
        var doc = XDocument.Parse(xmlContent);
        var providerId = doc.Root?.Element("AktorId")?.Value;
        
        var result = new DocumentResult
        {
            DocumentId = documentId,
            ProviderId = providerId
        };
        
        return result;
    }
}