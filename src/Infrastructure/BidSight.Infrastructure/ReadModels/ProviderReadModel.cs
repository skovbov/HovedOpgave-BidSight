namespace BidSight.Infrastructure.ReadModels;

public class ProviderReadModel
{
    public string ProviderId { get; set; }
    public DateOnly Date { get; set; }
    public string DocumentId { get; set; }
    public int SimpleBids { get; set; }
    public int TechnicalLinkedBids { get; set; }
    public int MultipartBids { get; set; }
    public int ExclusiveBids { get; set; }
}