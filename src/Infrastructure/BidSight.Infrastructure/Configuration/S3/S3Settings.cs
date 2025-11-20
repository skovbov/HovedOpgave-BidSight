namespace BidSight.Infrastructure.Configuration;

public class S3Settings
{
    public const string SectionName = "S3";
    
    public string ServiceUrl { get; set; } = string.Empty;
    public string AccessKeyId { get; set; } = string.Empty;
    public string SecretAccessKey { get; set; } = string.Empty;
    public string BucketName { get; set; } = string.Empty;
}