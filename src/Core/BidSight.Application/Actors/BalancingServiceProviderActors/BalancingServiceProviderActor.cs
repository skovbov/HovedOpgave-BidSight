using Akka.Actor;
using Akka.Persistence;
using Akka.Persistence.Journal;
using BidSight.Application.Actors.BalancingServiceProviderActors.Commands;
using BidSight.Application.Actors.BalancingServiceProviderActors.Models;
using BidSight.Application.Actors.BalancingServiceResourceActors;
using BidSight.Domain.Entities;

namespace BidSight.Application.Actors.BalancingServiceProviderActors;

public class BalancingServiceProviderActor : ReceivePersistentActor
{
    private readonly string _providerId;
    private BalancingServiceProviderState _state = new();
    
    public override string PersistenceId => $"BalancingServiceProvider-{_providerId}";
    private static readonly string[] EventTags = { "provider-event" };
    public BalancingServiceProviderActor(string providerId)
    {
        _providerId = providerId;
        
        Command<ProcessDocument>(cmd => HandleProcessDocument(cmd));
        Recover<DocumentProcessed>(evt => _state = _state.Apply(evt));
    }

    private void HandleProcessDocument(ProcessDocument cmd)
    {
        if (_state.HasProcessedDocument(cmd.DocumentId))
            return;
        
        var bidTypeCounts = CalculateBidTypeCounts(cmd.Document.Bids);
        
        var evtToPersist = new DocumentProcessed(
            ProviderId: cmd.Document.SenderMarketParticipantId,
            DocumentId: cmd.DocumentId,
            BidTypeCounts: bidTypeCounts,
            Date: DateOnly.FromDateTime(cmd.Document.Bids.First().Start),
            ProcessedAt: DateTimeOffset.Now);
                
        PersistAll(new[] { new Tagged(evtToPersist, EventTags)}, persistedEvt =>
        {
            if (persistedEvt is var tagged && tagged.Payload is DocumentProcessed docEvt)
            {
                _state = _state.Apply(docEvt);
            }
                
            foreach(var bid in cmd.Document.Bids)
            {
                var ressourceIds = bid.RessourceId
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(r => r.Trim())
                    .ToList();
                
                foreach (var ressourceId in ressourceIds)
                {
                    var childActor = BalancingServiceResourceActor.GetOrCreateActor(Context, ressourceId);
                
                    childActor.Tell(new BalancingServiceResourceActors.Commands.ProcessDocument(
                        cmd.DocumentId,
                        cmd.Document.SenderMarketParticipantId,
                        bid));
                }
            }
        });
    }
    
    private BidTypeCounts CalculateBidTypeCounts(List<Bid> bids)
    {
        var counts = new BidTypeCounts();

        var seenMultipartIds = new HashSet<string>();
        var seenExclusiveIds = new HashSet<string>();
        var seenTechnicalIds = new HashSet<string>();

        foreach (var bid in bids)
        {
            if (!string.IsNullOrEmpty(bid.ExclusiveBidsIdentification))
            {
                if (seenExclusiveIds.Add(bid.ExclusiveBidsIdentification))
                {
                    counts.ExclusiveBids++;
                }
            }
            else if (!string.IsNullOrEmpty(bid.MultipartBidsIdentification))
            {
                if (seenMultipartIds.Add(bid.MultipartBidsIdentification))
                {
                    counts.MultipartBids++;
                }
            }
            else if (!string.IsNullOrEmpty(bid.TechnicalLinkedBidsId))
            {
                if (seenTechnicalIds.Add(bid.TechnicalLinkedBidsId))
                {
                    counts.TechnicalLinkedBids++;
                }
            }
            else
            {
                counts.SimpleBids++;
            }
        }
        
        return counts;
    }
    
    public static IActorRef GetOrCreateActor(IUntypedActorContext context, string providerId)
    {
        var actorName = $"BalancingServiceProvider-{providerId}";
        var child = context.Child(actorName);

        if (child.IsNobody())
        {
            var props = Props.Create(() => new BalancingServiceProviderActor(providerId));
            child =  context.ActorOf(props, actorName);
        }
        
        return child;
    }
}