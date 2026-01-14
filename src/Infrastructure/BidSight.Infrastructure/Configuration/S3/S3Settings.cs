using Microsoft.Extensions.Configuration;

namespace BidSight.Infrastructure.Configuration.S3;

public class S3Settings
{
    [ConfigurationKeyName("MINIO_URI")]
    public string ServiceURL { get; init; } = string.Empty;
    [ConfigurationKeyName("MINIO_ACCESSKEY")]
    public string AccesKey { get; init; } = string.Empty;
    [ConfigurationKeyName("MINIO_SECRETKEY")]
    public string SecretKey { get; init; } = string.Empty;
    public string BucketName { get; init; } = string.Empty;
}