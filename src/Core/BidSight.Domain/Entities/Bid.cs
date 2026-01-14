namespace BidSight.Domain.Entities;

public class Bid(string ressourceId, DateTime start, DateTime end, string? technicalLinkedBidsId, string? multipartBidsIdentification, string? exclusiveBidsIdentification)
{
    public string RessourceId { get; private set; } = ressourceId;
    public DateTime Start { get; private set; } = start;
    public DateTime End { get; private set; } = end;
    public string? TechnicalLinkedBidsId { get; private set; } = technicalLinkedBidsId;
    public string? MultipartBidsIdentification { get; set; } = multipartBidsIdentification;
    public string? ExclusiveBidsIdentification { get; set; } = exclusiveBidsIdentification;
}