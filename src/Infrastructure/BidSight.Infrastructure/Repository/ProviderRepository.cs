using BidSight.Application.Actors.BalancingServiceProviderActors.Commands;
using BidSight.Application.Repository;
using BidSight.Infrastructure.ReadModels;
using Microsoft.EntityFrameworkCore.Storage;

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
                DocumentId = evt.DocumentId
            };
            dbContext.Providers.Add(stats);
        }
        else
        {
            //TODO Mangler impl
        }
    }

    public void UpdateOffset(string projectionName, long offset)
    {
        var offsetRecord = dbContext.Set<ProjectionOffset>()
            .FirstOrDefault(x => x.ProjectionName == projectionName);

        if (offsetRecord == null)
        {
            offsetRecord = new ProjectionOffset
            {
                ProjectionName = projectionName,
                SequenceNr = offset,
            };
            dbContext.Set<ProjectionOffset>().Add(offsetRecord);
        }
        else
        {
            offsetRecord.SequenceNr = offset;
        }
    }

    public void SaveChanges()
    {
        dbContext.SaveChanges();
    }
    
    public long GetLastOffset(string projectionName)
    {
        var offsetRecord = dbContext.Set<ProjectionOffset>()
            .FirstOrDefault(x => x.ProjectionName == projectionName);
    
        return offsetRecord?.SequenceNr ?? 0;
    }
}