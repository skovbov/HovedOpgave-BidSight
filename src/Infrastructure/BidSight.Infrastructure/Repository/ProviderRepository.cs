using BidSight.Application.Actors.BalancingServiceProviderActors.Commands;
using BidSight.Application.Repository;
using BidSight.Infrastructure.ReadModels;

namespace BidSight.Infrastructure.Repository;

public class ProviderRepository(ReadModelDbContext dbContext) : IProviderRepository
{
    public void ProjectProviderEvent(DocumentProcessed evt)
    {
        var date = evt.Date;
        
        var stats = dbContext.Providers.Find(evt.ProviderId, date);

        if (stats == null)
        {
            stats = new ProviderReadModel
            {
                ProviderId = evt.ProviderId,
                Date = date,
                DocumentId = evt.DocumentId,
            };
            dbContext.Providers.Add(stats);
        }
        IncrementBidCounts(evt, stats);
    }

    private void IncrementBidCounts(DocumentProcessed evt, ProviderReadModel stats)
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