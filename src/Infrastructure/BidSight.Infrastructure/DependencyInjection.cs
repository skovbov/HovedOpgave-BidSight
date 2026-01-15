using BidSight.Application.Parsers;
using BidSight.Application.Queries;
using BidSight.Application.Repository;
using BidSight.Application.Storage;
using BidSight.Infrastructure.Configuration.Akka;
using BidSight.Infrastructure.Configuration.GeoData;
using BidSight.Infrastructure.Configuration.Postgres;
using BidSight.Infrastructure.Configuration.S3;
using BidSight.Infrastructure.Parsers;
using BidSight.Infrastructure.Queries;
using BidSight.Infrastructure.Repository;
using BidSight.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BidSight.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IReserveBidXmlParser, ReserveBidXmlParser>();
        services.AddS3Storage(configuration);
        services.AddAkkaConfiguration(configuration);
        services.AddHostedService<KafkaConsumerService>();
        services.AddGeoDataConfiguration(configuration);
        services.AddDatabase(configuration);
        services.AddScoped<IProviderRepository, ProviderRepository>();
        services.AddScoped<IResourceRepository, ResourceRepository>();
        services.AddScoped<IProviderQuery, ProviderQuery>();
        services.AddScoped<IRessourceQuery, RessourceQuery>();
        
        return services;
    }
}