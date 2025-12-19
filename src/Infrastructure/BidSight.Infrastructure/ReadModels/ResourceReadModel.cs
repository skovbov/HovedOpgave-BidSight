namespace BidSight.Infrastructure.ReadModels;

public class ResourceReadModel
{
    public string ResourceId { get; set; }
    public DateOnly Date { get; set; }
    public string ProviderId { get; set; }
    public decimal Longitude { get; set; }
    public decimal Latitude { get; set; }
}