using System.Net.Http.Json;
using BidSight.Application.ExternalServices;

namespace BidSight.Infrastructure.ExternalServices;

public class GeoDataProxy(HttpClient client) : IGeoDataProxy
{
    public async Task<GeoData> GetGeoDataAsync(string ressourceId)
    {
        var respone = await client.GetAsync($"Mangler");
        respone.EnsureSuccessStatusCode();

        return await respone.Content.ReadFromJsonAsync<GeoData>();
    }
}