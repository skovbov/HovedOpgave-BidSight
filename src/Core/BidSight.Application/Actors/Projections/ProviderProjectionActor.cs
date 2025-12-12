using Akka.Actor;
using Akka.Persistence.Query;
using BidSight.Application.Actors.BalancingServiceProviderActors.Commands;
using BidSight.Application.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace BidSight.Application.Actors.Projections;

public class ProviderProjectionActor : ReceiveActor
{
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public ProviderProjectionActor(IServiceScopeFactory serviceScopeFactory)
    {
        _serviceScopeFactory = serviceScopeFactory;

        Receive<EventEnvelope>(HandleEventEnvelope);
    }
    
    private void HandleEventEnvelope(EventEnvelope envelope)
    { 
        if(envelope.Event is not DocumentProcessed evt)
            return;
        
        if (envelope.Offset is not Sequence seq)
            return;
        
        using var scope = _serviceScopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IProviderRepository>();
        
        repo.ProjectProviderEvent(evt);
        repo.UpdateOffset("provider-projection", seq.Value);
        repo.SaveChanges();
    }
}