namespace BidSight.Domain.Entities;

public class ReserveBidDocument(
    string senderMarketParticipantId,
    DateTime periodStart,
    DateTime periodEnd,
    List<Bid> bids)
{
    public string SenderMarketParticipantId { get; private set; } = senderMarketParticipantId;
    public DateTime PeriodStart { get; private set; } = periodStart;
    public DateTime PeriodEnd { get; private set; } = periodEnd;
    public List<Bid> Bids { get; private set; } = bids;
}