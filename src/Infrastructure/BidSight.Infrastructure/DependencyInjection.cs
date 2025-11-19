using Amazon.S3;
using BidSight.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BidSight.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHostedService<KafkaConsumerService>();
        services.AddAWSService<IAmazonS3>(configuration.GetAWSOptions());
        services.AddSingleton<IS3DocumentService, S3DocumentService>();
        
        return services;
    }
}