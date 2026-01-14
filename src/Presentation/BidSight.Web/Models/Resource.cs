namespace BidSight.Web.Models;

public class Resource
{
    public string ResourceId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateOnly Date { get; set; }
    public int SimpleBids { get; set; }
    public int TechnicalLinkedBids { get; set; }
    public int MultipartBids { get; set; }
    public int ExclusiveBids { get; set; }
}

