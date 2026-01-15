using Amazon.Auth.AccessControlPolicy;
using BidSight.Application.Actors.BalancingServiceResourceActors.Commands;
using BidSight.Application.Repository;
using BidSight.Infrastructure.ReadModels;

namespace BidSight.Infrastructure.Repository;

public class ResourceRepository(ReadModelDbContext dbContext) : IResourceRepository
{
    public void ProjectResourceEvent(DocumentProcessed evt)
    {
        var date = evt.Date;
        
        var stats = dbContext.Resources.Find(evt.RessourceId, date);

        if (stats == null)
        {
            stats = new ResourceReadModel
            {
                ResourceId = evt.RessourceId,
                Date = date,
                ProviderId = evt.ProviderId,
                Latitude = evt.Location.Latitude,
                Longitude = evt.Location.Longitude,
            };
            dbContext.Resources.Add(stats);
        }
        IncrementBidCounts(evt, stats);
    }

    private void IncrementBidCounts(DocumentProcessed evt, ResourceReadModel stats)
    {
        stats.ExclusiveBids += evt.BidTypeCounts.ExclusiveBids;
        stats.MultipartBids += evt.BidTypeCounts.MultipartBids;
        stats.SimpleBids += evt.BidTypeCounts.SimpleBids;
        stats.TechnicalLinkedBids += evt.BidTypeCounts.TechnicalLinkedBids;
    }
    public void SaveChanges()
    {
        dbContext.SaveChanges();
    }
    
    
}