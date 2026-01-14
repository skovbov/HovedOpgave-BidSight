namespace BidSight.Infrastructure.Configuration.GeoData;

public class GeoDataSettings
{
    public const string SectionName = "GeoData";
    public string BaseUrl { get; init; } = string.Empty;
    public string ApiKey { get; init; } = string.Empty;
}