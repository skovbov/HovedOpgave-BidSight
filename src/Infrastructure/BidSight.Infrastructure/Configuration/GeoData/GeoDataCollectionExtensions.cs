using System.Net;
using BidSight.Application.ExternalServices;
using BidSight.Infrastructure.ExternalServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;

namespace BidSight.Infrastructure.Configuration.GeoData;

public static class GeoDataCollectionExtensions
{
    public static IServiceCollection AddGeoDataConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration.GetSection(GeoDataSettings.SectionName)
            .Get<GeoDataSettings>()
                       ?? throw new InvalidOperationException("GeoDate settings not configured");;

        services.AddHttpClient<IGeoDataProxy, GeoDataProxy>(client =>
            {
                client.BaseAddress = new Uri(settings.BaseUrl);
                client.DefaultRequestHeaders.Add("X-API-KEY", settings.ApiKey);
            })
            .SetHandlerLifetime(TimeSpan.FromMinutes(5))
            .AddPolicyHandler(GetRetryPolicy());
        
        return services;
    }
    
    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(msg => msg.StatusCode == HttpStatusCode.TooManyRequests)
            .WaitAndRetryAsync(6, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
    }
}