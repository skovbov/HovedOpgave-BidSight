namespace BidSight.Api.Endpoints;

public static class BidsEndpoint
{
    public static void MapEndpoints(this WebApplication app)
    {
        app.MapGet("/bids",
            async () =>
            {

            });

        app.MapGet("/bids/{resourceId}",
            async () =>
            {

            });
    }
}