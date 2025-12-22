using BidSight.Application.Actors.BalancingServiceProviderActors.Commands;
using BidSight.Application.Repository;
using BidSight.Infrastructure.ReadModels;

namespace BidSight.Infrastructure.Repository;

public class ProviderRepository(ReadModelDbContext dbContext) : IProviderRepository
{
    public void ProjectProviderEvent(DocumentProcessed evt)
    {
        var date = DateOnly.FromDateTime(evt.ProcessedAt.Date);
        
        var stats = dbContext.Providers.Find(evt.ProviderId, date);

        if (stats == null)
        {
            stats = new ProviderReadModel
            {
                ProviderId = evt.ProviderId,
                Date = date,
                DocumentId = evt.DocumentId,
                ExclusiveBids = evt.BidTypeCounts.ExclusiveBids,
                MultipartBids = evt.BidTypeCounts.MultipartBids,
                SimpleBids = evt.BidTypeCounts.SimpleBids,
                TechnicalLinkedBids = evt.BidTypeCounts.TechnicalLinkedBids
            };
            dbContext.Providers.Add(stats);
        }
        else
        {
            stats.ExclusiveBids += evt.BidTypeCounts.ExclusiveBids;
            stats.MultipartBids += evt.BidTypeCounts.MultipartBids;
            stats.SimpleBids += evt.BidTypeCounts.SimpleBids;
            stats.TechnicalLinkedBids += evt.BidTypeCounts.TechnicalLinkedBids;
        }
    }
    public void SaveChanges()
    {
        dbContext.SaveChanges();
    }
}