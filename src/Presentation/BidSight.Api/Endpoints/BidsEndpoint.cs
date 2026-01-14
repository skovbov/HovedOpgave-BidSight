using BidSight.Application.Queries;

namespace BidSight.Api.Endpoints;

public static class BidsEndpoint
{
    public static void MapEndpoints(this WebApplication app)
    {
        app.MapGet("/providers",
            async (IProviderQuery query) => await query.GetAllProviders());

        app.MapGet("/resource/{resourceId}",
            async (string resourceId, IRessourceQuery query) => await query.GetRessourcesForProvider(resourceId));
    }
}