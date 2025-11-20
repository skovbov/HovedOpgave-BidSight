using Akka.Actor;
using Akka.Hosting;
using Akka.Persistence.Sql.Config;
using Akka.Persistence.Sql.Hosting;
using Amazon.S3;
using BidSight.Application.Actors;
using BidSight.Infrastructure.Configuration;
using BidSight.Infrastructure.Configuration.S3;
using BidSight.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BidSight.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var postgresSettings = configuration
                                   .GetSection(PostgresSettings.SectionName)
                                   .Get<PostgresSettings>() 
                               ?? throw new InvalidOperationException("Postgres settings not configured");
        
        services.AddAkka("ActorSystem", configurationBuilder =>
        {
            configurationBuilder
                .ConfigureLoggers(setup =>
                {
                    setup.LogLevel = Akka.Event.LogLevel.DebugLevel; 
                    setup.AddLoggerFactory(); 
                })
                .WithSqlPersistence(
                    connectionString: postgresSettings.GetConnectionString(),
                    providerName: LinqToDB.ProviderName.PostgreSQL,
                    autoInitialize: true,
                    tagStorageMode: TagMode.Both
                )
                .WithActors((system, registry) =>
                {
                    // Tilføj actors her
                    system.ActorOf(Props.Create(() => new TestActor()), "test");
                });
        });
        
        services.AddHostedService<KafkaConsumerService>();
        services.AddS3Storage(configuration);
        services.AddSingleton<IS3DocumentService, S3DocumentService>();
        
        return services;
    }
}