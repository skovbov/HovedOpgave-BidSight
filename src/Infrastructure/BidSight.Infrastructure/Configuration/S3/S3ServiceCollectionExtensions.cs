using Amazon.S3;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BidSight.Infrastructure.Configuration.S3;

public static class S3ServiceCollectionExtensions
{
    public static IServiceCollection AddS3Storage(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        var settings = configuration
                           .Get<S3Settings>() 
                       ?? throw new InvalidOperationException("S3 settings not configured");
        
        var config = new AmazonS3Config
        {
            ServiceURL = settings.MINIO_URI,
            ForcePathStyle = true,
        };
        
        var client = new AmazonS3Client(
            settings.MINIO_ACCESSKEY,
            settings.MINIO_SECRETKEY,
            config
        );
        
        services.AddSingleton<IAmazonS3>(client);
        return services;
    }
}