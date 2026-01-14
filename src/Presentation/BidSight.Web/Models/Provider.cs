namespace BidSight.Web.Models;

public class Provider
{
    public string ProviderId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public int SimpleBids { get; set; }
    public int TechnicalLinkedBids { get; set; }
    public int MultipartBids { get; set; }
    public int ExclusiveBids { get; set; }
    public bool IsSelected { get; set; }
}

