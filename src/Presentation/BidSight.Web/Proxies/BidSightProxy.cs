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

    public async Task<Bids> GetBidsForResource(string resourceId)
    {
        // TODO Mangler
        var respone = await client.GetAsync($"resource/{resourceId}");
        respone.EnsureSuccessStatusCode();

        return await respone.Content.ReadFromJsonAsync<Bids>();
    }
    
    public async Task<List<Resource>> GetProviderResources(string providerId)
    {
        // TODO: Implementer dette API kald
        var response = await client.GetAsync($"/providers/{providerId}/resources");
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<Resource>>();
    }
}

public interface IBidSightProxy
{
    Task<List<Provider>> GetAllBidsForProviders();
    Task<Bids> GetBidsForResource(string resourceId);
    
    // TODO: Implementer denne metode til at hente resources for en provider
    Task<List<Resource>> GetProviderResources(string providerId);
}

public record Bids(string Test);