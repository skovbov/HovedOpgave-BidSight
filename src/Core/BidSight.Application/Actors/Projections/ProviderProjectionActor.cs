using Akka.Actor;
using Akka.Persistence.Query;
using BidSight.Application.Actors.BalancingServiceProviderActors.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace BidSight.Application.Actors.Projections;

public class ProviderProjectionActor : ReceiveActor
{
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public ProviderProjectionActor(IServiceScopeFactory serviceScopeFactory)
    {
        _serviceScopeFactory = serviceScopeFactory;

        Receive<EventEnvelope>(envelope =>
        {
            if (envelope.Event is DocumentProcessed evt)
            {
                HandleDocumentProcessed(evt);
            }
        });
    }
    
    private void HandleDocumentProcessed(DocumentProcessed evt)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        

    }
}