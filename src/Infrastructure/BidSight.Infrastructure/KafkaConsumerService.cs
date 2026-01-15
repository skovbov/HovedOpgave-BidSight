using System.Text.Json;
using Akka;
using Akka.Actor;
using Akka.Event;
using Akka.Hosting;
using Akka.Streams;
using Akka.Streams.Dsl;
using Akka.Streams.Kafka.Dsl;
using Akka.Streams.Kafka.Messages;
using Akka.Streams.Kafka.Helpers;
using Akka.Streams.Kafka.Settings;
using BidSight.Application.Actors.OrchestratorActor;
using BidSight.Infrastructure.Dtos;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace BidSight.Infrastructure;

public class KafkaConsumerService(ActorSystem actorSystem, IConfiguration configuration, IActorRegistry actorRegistry) : IHostedService
{
    private readonly ILoggingAdapter _log = actorSystem.Log; 
    private Task<Done>? _kafkaCompletion;
    private IControl? _kafkaControl;
    private IActorRef? _orchestrator;
    
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _orchestrator = await actorRegistry.GetAsync<OrchestratorActor>(cancellationToken);
        
        var committerSettings = CommitterSettings.Create(actorSystem)
            .WithMaxBatch(100)
            .WithMaxInterval(TimeSpan.FromSeconds(5))
            .WithParallelism(1)
            .WithCommitWhen(CommitWhen.OffsetFirstObserved.Instance);
        
        _log.Info("Starting Kafka consumer service");  
        
        var consumerSettings = ConsumerSettings<string, string>
            .Create(actorSystem, Deserializers.Utf8, Deserializers.Utf8)
            .WithBootstrapServers(configuration.GetConnectionString("kafka")!)
            .WithGroupId(configuration["Kafka:GroupId"]!)
            .WithProperty("session.timeout.ms", "6000")
            .WithProperty("auto.offset.reset", "earliest");
        
        var (control, completion) = KafkaConsumer
            .CommittableSource(consumerSettings, Subscriptions.Topics(configuration["Kafka:Topic"]!))
            //.Throttle(1, TimeSpan.FromSeconds(1), 1, ThrottleMode.Shaping)
            .SelectAsync(parallelism: 1, async message =>
            {
                var documentIdDto = JsonSerializer.Deserialize<DocumentIdMessage>(message.Record.Message.Value);
                
                _log.Info($"Received message with value {documentIdDto.DocumentId}");  
                
                _orchestrator.Tell(new ProcessDocumentId(documentIdDto.DocumentId));
                
                return message.CommitableOffset as ICommittable;
            })
            .ToMaterialized(Committer.Sink(committerSettings), Keep.Both)
            .Run(actorSystem.Materializer());
        
        _kafkaCompletion = completion;
        _kafkaControl = control;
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