namespace BidSight.Infrastructure.ReadModels;

public class ResourceReadModel
{
    public string ResourceId { get; set; }
    public DateOnly Date { get; set; }
    public string ProviderId { get; set; }
    public decimal Longitude { get; set; }
    public decimal Latitude { get; set; }
    public int SimpleBids { get; set; }
    public int TechnicalLinkedBids { get; set; }
    public int MultipartBids { get; set; }
    public int ExclusiveBids { get; set; }
}