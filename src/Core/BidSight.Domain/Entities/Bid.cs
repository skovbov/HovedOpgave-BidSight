namespace BidSight.Domain.Entities;

public class Bid
{
    public string RessourceId { get; private set; } = "";
    public DateTime Start { get; private set; }
    public DateTime End { get; private set; }
    public string LinkedBidsId { get; private set; } = "";

    public Bid(string ressourceId, DateTime start, DateTime end, string linkedBidsId)
    {
        RessourceId = ressourceId;
        Start = start;
        End = end;
        LinkedBidsId = linkedBidsId;
    }
    
    private Bid() { }
}