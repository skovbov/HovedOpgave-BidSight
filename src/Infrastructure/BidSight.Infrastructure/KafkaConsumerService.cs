using Akka;
using Akka.Actor;
using Akka.Streams;
using Akka.Streams.Dsl;
using Akka.Streams.Kafka.Dsl;
using Akka.Streams.Kafka.Messages;
using Akka.Streams.Kafka.Helpers;
using Akka.Streams.Kafka.Settings;
using BidSight.Application.Actors.OrchestratorActor;
using BidSight.Application.Storage;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace BidSight.Infrastructure;

public class KafkaConsumerService(ActorSystem actorSystem, IConfiguration configuration, IS3DocumentService s3DocumentService, IActorRef? orchestrator) : IHostedService
{
    private Task<Done>? _kafkaCompletion;
    private IControl? _kafkaControl;
    private IActorRef? _orchestrator;
    
    public Task StartAsync(CancellationToken cancellationToken)
    {
        _orchestrator = actorSystem.ActorOf(
            Props.Create<OrchestratorActor>(), "orchestrator");
        
        var committerSettings = CommitterSettings.Create(actorSystem)
            .WithMaxBatch(100)
            .WithMaxInterval(TimeSpan.FromSeconds(5))
            .WithParallelism(1)
            .WithCommitWhen(CommitWhen.OffsetFirstObserved.Instance);
        
        var consumerSettings = ConsumerSettings<string, string>
            .Create(actorSystem, Deserializers.Utf8, Deserializers.Utf8)
            .WithBootstrapServers(configuration["Kafka:BootstrapServer"]!)
            .WithGroupId(configuration["Kafka:GroupId"]!)
            .WithProperty("session.timeout.ms", "6000")
            .WithProperty("auto.offset.reset", "earliest");
        
        var (control, completion) = KafkaConsumer
            .CommittableSource(consumerSettings, Subscriptions.Topics(configuration["Kafka:Topic"]!))
            .SelectAsync(parallelism: 1, async message =>
            {
                //TODO Tilføj logging
                
                _orchestrator.Tell(new ProcessDocumentId(message.Record.Message.Value));
                
                return message.CommitableOffset as ICommittable;
            })
            .ToMaterialized(Committer.Sink(committerSettings), Keep.Both)
            .Run(actorSystem.Materializer());
        
        _kafkaCompletion = completion;
        _kafkaControl = control;
        return Task.CompletedTask;
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _kafkaControl.DrainAndShutdown(_kafkaCompletion);
            //TODO Logging
        }
        catch (Exception e)
        {
            //TODO Logging
        }
    }
}