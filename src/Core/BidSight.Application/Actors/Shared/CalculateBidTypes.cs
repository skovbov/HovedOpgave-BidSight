using BidSight.Application.Actors.Shared.Models;
using BidSight.Domain.Entities;

namespace BidSight.Application.Actors.Shared;

public static class CalculateBidTypes
{
    public static BidTypeCounts CalculateBidTypeCounts(List<Bid> bids)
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
            else
            {
                counts.SimpleBids++;
            }
            
            if (!string.IsNullOrEmpty(bid.TechnicalLinkedBidsId))
            {
                if (seenTechnicalIds.Add(bid.TechnicalLinkedBidsId))
                {
                    counts.TechnicalLinkedBids++;
                }
            }
        }
        
        return counts;
    }
}