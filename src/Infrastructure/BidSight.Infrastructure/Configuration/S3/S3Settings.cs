namespace BidSight.Infrastructure.Configuration.S3;

public class S3Settings
{
    public string MINIO_URI { get; set; } = string.Empty;
    public string MINIO_ACCESSKEY { get; set; } = string.Empty;
    public string MINIO_SECRETKEY { get; set; } = string.Empty;
    public string BucketName { get; set; } = string.Empty;
}