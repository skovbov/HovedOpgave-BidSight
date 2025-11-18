using Microsoft.Extensions.DependencyInjection;

namespace BidSight.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddHostedService<KafkaConsumerService>();
        
        return services;
    }
}