using Akka.Event;
using Akka.Hosting;
using Akka.Persistence.Sql.Config;
using Akka.Persistence.Sql.Hosting;
using Akka.Streams.Kafka.Settings;
using BidSight.Application.Actors.OrchestratorActor;
using BidSight.Application.Actors.Projections;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BidSight.Infrastructure.Configuration.Akka;

public static class AkkaServiceCollectionExtensions
{
    public static IServiceCollection AddAkkaConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var postgresSettings = configuration
                                   .Get<PostgresSettings>() 
                               ?? throw new InvalidOperationException("Postgres settings not configured");
        
        services.AddAkka("ActorSystem", configurationBuilder =>
        {
            configurationBuilder
                .ConfigureLoggers(setup =>
                {
                    setup.LogLevel = LogLevel.InfoLevel;
                    setup.AddLoggerFactory(); 
                })
                // .AddHocon(@"
                //     akka.persistence.journal.sql {
                //         max-concurrent-writes = 6
                //     }
                // ", HoconAddMode.Append)
                .AddHocon(KafkaExtensions.DefaultSettings, HoconAddMode.Append)
                .WithSqlPersistence(
                    connectionString: postgresSettings.GetConnectionString(),
                    providerName: LinqToDB.ProviderName.PostgreSQL,
                    autoInitialize: true,
                    tagStorageMode: TagMode.TagTable
                )
                .WithActors((system, registry, resolver) =>
                {
                    var orchestratorProps = resolver.Props<OrchestratorActor>();
                    var orchestrator = system.ActorOf(orchestratorProps, "orchestrator");
                    registry.Register<OrchestratorActor>(orchestrator);
                    
                    var providerProjectionActor = system.ActorOf(
                        resolver.Props<ProviderProjectionActor>(), 
                        "provider-projection");
                    
                    var resourceProjectionActor = system.ActorOf(
                        resolver.Props<ResourceProjectionActor>(),
                        "resource-projection");
                });
        });
        
        return services;
    }
}