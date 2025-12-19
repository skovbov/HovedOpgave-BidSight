namespace BidSight.Domain.Entities;

public class Bid(string ressourceId, DateTime start, DateTime end, string linkedBidsId)
{
    public string RessourceId { get; private set; } = ressourceId;
    public DateTime Start { get; private set; } = start;
    public DateTime End { get; private set; } = end;
    public string LinkedBidsId { get; private set; } = linkedBidsId;
}