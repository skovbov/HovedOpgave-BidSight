namespace BidSight.Application.Actors.BalancingServiceProviderActors.Models;

public record BidTypeCounts
{
    public int SimpleBids { get; set; }
    public int TechnicalLinkedBids { get; set; }
    public int MultipartBids { get; set; }
    public int ExclusiveBids { get; set; }
}