using BidSight.Application.Actors.BalancingServiceResourceActors.Commands;
using BidSight.Application.Actors.BalancingServiceResourceActors.Models;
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
        IncrementCount(evt, stats);
    }

    private void IncrementCount(DocumentProcessed evt, ResourceReadModel stats)
    {
        switch (evt.BidType)
        {
            case BidType.Simple:
                stats.SimpleBids++;
                break;
            case BidType.Technical:
                stats.TechnicalLinkedBids++;
                break;
            case BidType.Multipart:
                stats.MultipartBids++;
                break;
            case BidType.Exclusive:
                stats.ExclusiveBids++;
                break;
        }
    }
    public void SaveChanges()
    {
        dbContext.SaveChanges();
    }
    
    
}