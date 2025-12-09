using System.Net.Http.Json;
using BidSight.Application.ExternalServices;

namespace BidSight.Infrastructure.ExternalServices;

public class GeoDataProxy(HttpClient client) : IGeoDataProxy
{
    public async Task<GeoDataDto> GetGeoDataAsync(string ressourceId)
    {
        var response = await client.GetAsync($"/BalancingServiceResource/{ressourceId}");
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<GeoDataDto>();
    }
}