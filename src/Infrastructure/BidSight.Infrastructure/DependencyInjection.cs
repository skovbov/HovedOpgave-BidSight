using Akka.Actor;
using Akka.Hosting;
using Akka.Persistence.Sql.Config;
using Akka.Persistence.Sql.Hosting;
using BidSight.Application.Actors;
using BidSight.Infrastructure.Configuration;
using BidSight.Infrastructure.Configuration.Akka;
using BidSight.Infrastructure.Configuration.S3;
using BidSight.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BidSight.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAkkaConfiguration(configuration);
        services.AddHostedService<KafkaConsumerService>();
        services.AddS3Storage(configuration);
        services.AddSingleton<IS3DocumentService, S3DocumentService>();
        
        return services;
    }
}