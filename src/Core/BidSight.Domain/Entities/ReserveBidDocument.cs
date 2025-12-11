namespace BidSight.Domain.Entities;

public class ReserveBidDocument
{
    public string SenderMarketParticipantId { get; private set; } = "";
    public DateTime PeriodStart { get; private set; }
    public DateTime PeriodEnd { get; private set; }
    public List<Bid> Bids { get; private set; } = new();

    public ReserveBidDocument(
        string senderMarketParticipantId, 
        DateTime periodStart, 
        DateTime periodEnd, 
        List<Bid> bids)
    {
        SenderMarketParticipantId = senderMarketParticipantId;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        Bids = bids;
    }
    
    private ReserveBidDocument() { }
}