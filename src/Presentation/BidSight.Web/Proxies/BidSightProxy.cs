﻿using System.Net.Http.Json;
using BidSight.Web.Models;

namespace BidSight.Web.Proxies;

public class BidSightProxy(HttpClient client) : IBidSightProxy
{
    public async Task<List<Provider>> GetAllBidsForProviders()
    {
        // TODO Mangler
        var response = await client.GetAsync($"/providers");
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<Provider>>();
    }

    public async Task<List<Resource>> GetBidsForResource(string resourceId)
    {
        // TODO Mangler
        var respone = await client.GetAsync($"resource/{resourceId}");
        respone.EnsureSuccessStatusCode();

        return await respone.Content.ReadFromJsonAsync<List<Resource>>();
    }
}

public interface IBidSightProxy
{
    Task<List<Provider>> GetAllBidsForProviders();
    Task<List<Resource>> GetBidsForResource(string resourceId);
}

public record Bids(string Test);