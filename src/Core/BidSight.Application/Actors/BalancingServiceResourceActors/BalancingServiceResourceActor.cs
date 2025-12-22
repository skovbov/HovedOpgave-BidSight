using Akka.Actor;
using Akka.DependencyInjection;
using Akka.Persistence;
using Akka.Persistence.Journal;
using BidSight.Application.Actors.BalancingServiceResourceActors.Commands;
using BidSight.Application.Actors.BalancingServiceResourceActors.Models;
using BidSight.Application.ExternalServices;
using BidSight.Domain.Entities;

namespace BidSight.Application.Actors.BalancingServiceResourceActors;

public class BalancingServiceResourceActor : ReceivePersistentActor
{
    private readonly  string _resourceId;
    private readonly IGeoDataProxy _geoDataProxy;
    private BalancingServiceResourceState _state = new();
    private static readonly string[] EventTags = { "resource-event" };
    
    public override string PersistenceId => $"BalancingServiceResource-{_resourceId}";
    public BalancingServiceResourceActor(string resourceId, IGeoDataProxy geoDataProxy)
    {
        _resourceId = resourceId;
        _geoDataProxy = geoDataProxy;

        CommandAsync<ProcessDocument>(HandleProcessDocument);
        Recover<DocumentProcessed>(evt => _state = _state.Apply(evt));
    }

    private async Task HandleProcessDocument(ProcessDocument cmd)
    {
        if (_state.HasProcessedDocument(cmd.DocumentId))
            return;
        
        var bidType = DetermineBidType(cmd.Bid);
        
        var geoDataDto = await _geoDataProxy.GetGeoDataAsync(_resourceId);
        var geoData = new GeoLocationData(geoDataDto.longitude, geoDataDto.latitude);
        
        var evtToPersist = new DocumentProcessed(
            RessourceId: _resourceId,
            ProviderId: cmd.ProviderId,
            DocumentId: cmd.DocumentId,
            BidType: bidType,
            Location: geoData,
            Date: DateOnly.FromDateTime(cmd.Bid.Start),
            ProcessedAt: DateTimeOffset.Now);
        
        var taggedEvent = new Tagged(evtToPersist, EventTags);
        
        PersistAsync(taggedEvent, persistedEvt =>
        {
            if (persistedEvt is Tagged { Payload: DocumentProcessed documentProcessed})
            {
                _state = _state.Apply(documentProcessed);
            }
        });
    }
    
    private BidType DetermineBidType(Bid bid)
    {
        if (!string.IsNullOrWhiteSpace(bid.ExclusiveBidsIdentification))
            return BidType.Exclusive;
        
        if (!string.IsNullOrWhiteSpace(bid.MultipartBidsIdentification))
            return BidType.Multipart;
        
        if (!string.IsNullOrWhiteSpace(bid.TechnicalLinkedBidsId))
            return BidType.Technical;
        
        return BidType.Simple;
    }

    public static IActorRef GetOrCreateActor(IUntypedActorContext context, string resourceId)
    {
        var childName = $"BalancingServiceResource-{resourceId}";
        var child = context.Child(childName);
        
        if (child.IsNobody())
        {
            var resolver = DependencyResolver.For(context.System);
            var props = resolver.Props<BalancingServiceResourceActor>(resourceId);
            child = context.ActorOf(props, childName);
        }
        
        return child; 
    }
}