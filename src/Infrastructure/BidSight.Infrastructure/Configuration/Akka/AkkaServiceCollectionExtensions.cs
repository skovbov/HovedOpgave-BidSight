using Akka.Event;
using Akka.Hosting;
using Akka.Persistence.Sql.Config;
using Akka.Persistence.Sql.Hosting;
using Akka.Streams.Kafka.Settings;
using BidSight.Application.Actors.OrchestratorActor;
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
                                   .GetSection(PostgresSettings.SectionName)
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
                .AddHocon(KafkaExtensions.DefaultSettings, HoconAddMode.Append)
                .WithSqlPersistence(
                    connectionString: postgresSettings.GetConnectionString(),
                    providerName: LinqToDB.ProviderName.PostgreSQL,
                    autoInitialize: true,
                    tagStorageMode: TagMode.Both
                )
                .WithActors((system, registry, resolver) =>
                {
                    var orchestratorProps = resolver.Props<OrchestratorActor>();
                    var orchestrator = system.ActorOf(orchestratorProps, "orchestrator");
                    
                    registry.Register<OrchestratorActor>(orchestrator);
                });
        });
        
        return services;
    }
}