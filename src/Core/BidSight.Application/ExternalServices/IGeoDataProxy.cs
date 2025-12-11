namespace BidSight.Application.ExternalServices;

public interface IGeoDataProxy
{
    Task<GeoDataDto> GetGeoDataAsync(string ressourceId);
}

public record GeoDataDto(decimal latitude, decimal longitude, string id);