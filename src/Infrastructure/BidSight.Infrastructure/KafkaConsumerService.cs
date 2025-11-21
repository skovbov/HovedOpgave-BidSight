using Akka;
using Akka.Actor;
using Akka.Streams;
using Akka.Streams.Dsl;
using Akka.Streams.Kafka.Dsl;
using Akka.Streams.Kafka.Messages;
using Akka.Streams.Kafka.Helpers;
using Akka.Streams.Kafka.Settings;
using BidSight.Infrastructure.Storage;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace BidSight.Infrastructure;

public class KafkaConsumerService(ActorSystem actorSystem, IConfiguration configuration, IS3DocumentService s3DocumentService) : IHostedService
{
    private Task<Done>? kafkaCompletion;
    private IControl? kafkaControl;
    
    public Task StartAsync(CancellationToken cancellationToken)
    {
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
            .SelectAsync(parallelism: 10, async message =>
            {
                //TODO Tilføj logging
                
                //TODO Hent dokument fra s3 bucket
                //s3DocumentService.GetDocumentAsync(documentId);
                
                //TODO Send videre til orchestrator for at handle message
                
                return message.CommitableOffset as ICommittable;
            })
            .ToMaterialized(Committer.Sink(committerSettings), Keep.Both)
            .Run(actorSystem.Materializer());
        
        kafkaCompletion = completion;
        kafkaControl = control;
        return Task.CompletedTask;
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        try
        {
            await kafkaControl.DrainAndShutdown(kafkaCompletion);
            //TODO Logging
        }
        catch (Exception e)
        {
            //TODO Logging
        }
    }
}