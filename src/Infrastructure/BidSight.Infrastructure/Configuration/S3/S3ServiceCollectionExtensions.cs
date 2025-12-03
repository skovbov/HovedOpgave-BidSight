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
        var config = new AmazonS3Config
        {
            ServiceURL = configuration["MINIO_URI"],
            ForcePathStyle = true,
        };
        
        var client = new AmazonS3Client(
            configuration["MINIO_ACCESSKEY"],
            configuration["MINIO_SECRETKEY"],
            config
        );
        
        services.AddSingleton<IAmazonS3>(client);
        return services;
    }
}