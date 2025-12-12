using Akka.Actor;
using Akka.Event;
using Akka.Hosting;
using Akka.Persistence.Query;
using Akka.Persistence.Sql.Config;
using Akka.Persistence.Sql.Hosting;
using Akka.Persistence.Sql.Query;
using Akka.Streams;
using Akka.Streams.Kafka.Settings;
using BidSight.Application.Actors.OrchestratorActor;
using BidSight.Application.Actors.Projections;
using BidSight.Application.Repository;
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
                    
                    var providerPojecetionProps = resolver.Props<ProviderProjectionActor>();
                    var providerProjectionActor = system.ActorOf(providerPojecetionProps, "provider-projection");
                    registry.Register<ProviderProjectionActor>(providerProjectionActor);
                    
                    SetupProjectionStream(system, providerProjectionActor, resolver.GetService<IServiceProvider>());
                });
        });
        
        return services;
    }
    
    private static void SetupProjectionStream(
        ActorSystem system,
        IActorRef projectionActor,
        IServiceProvider serviceProvider)
    {
        var readJournal = PersistenceQuery
            .Get(system)
            .ReadJournalFor<SqlReadJournal>(SqlReadJournal.Identifier);
        
        var startOffset = LoadLastOffset(serviceProvider);
    
        system.Log.Info("Starting projection from offset: {0}", startOffset);
        
        readJournal
            .EventsByTag("provider-event", startOffset)
            .RunForeach(envelope =>
            {
                projectionActor.Tell(envelope);
            }, system.Materializer());

        system.Log.Info("Projection stream started for tag: bid-event");
    }

    private static Offset LoadLastOffset(IServiceProvider serviceProvider)
    {
        try
        {
            using var scope = serviceProvider.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IProviderRepository>();
        
            var lastSequence = repo.GetLastOffset("provider-projection");
        
            return lastSequence == 0 
                ? Offset.NoOffset()
                : Offset.Sequence(lastSequence);
        }
        catch (Exception)
        {
            // Database/table not ready - start from beginning
            return Offset.NoOffset();
        }
    }
}