namespace BidSight.Infrastructure.ReadModels;

public class ProviderReadModel
{
    public string ProviderId { get; set; }
    public DateOnly Date { get; set; }
    public string DocumentId { get; set; }
}