using System.Net.Http.Json;

namespace BidSight.Web.Proxies;

public class BidSightProxy(HttpClient client) : IBidSightProxy
{
    public async Task<Bids> GetAllBidsForProviders()
    {
        // TODO Mangler
        var respone = await client.GetAsync($"Mangler");
        respone.EnsureSuccessStatusCode();

        return await respone.Content.ReadFromJsonAsync<Bids>();
    }

    public async Task<Bids> GetBidsForResource(string resourceId)
    {
        // TODO Mangler
        var respone = await client.GetAsync($"Mangler");
        respone.EnsureSuccessStatusCode();

        return await respone.Content.ReadFromJsonAsync<Bids>();
    }
}

public interface IBidSightProxy
{
    Task<Bids> GetAllBidsForProviders();
    Task<Bids> GetBidsForResource(string resourceId);
}

public record Bids(string test);