namespace BidSight.Application.ExternalServices;

public interface IGeoDataProxy
{
    Task<GeoData> GetGeoDataAsync(string ressourceId);
}

// TODO - skal stadig laves
public record GeoData(string location);