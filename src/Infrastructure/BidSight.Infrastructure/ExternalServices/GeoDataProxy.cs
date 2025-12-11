using System.Net.Http.Json;
using System.Text.Json;
using BidSight.Application.ExternalServices;
using Polly;

namespace BidSight.Infrastructure.ExternalServices;

public class GeoDataProxy(HttpClient client) : IGeoDataProxy
{
    public async Task<GeoDataDto> GetGeoDataAsync(string ressourceId)
    {
        return await GetRetryPolicyForProxy().ExecuteAsync(async () =>
        {
            var response = await client.GetAsync($"/BalancingServiceResource/{ressourceId}");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadFromJsonAsync<GeoDataDto>();

            return content ?? throw new InvalidOperationException("GeoData response content is null");
        });
    }

    private static IAsyncPolicy GetRetryPolicyForProxy()
    {
        return Policy
            .Handle<JsonException>()        
            .Or<InvalidOperationException>()     
            .WaitAndRetryAsync(6, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
    }
}