using BidSight.Application.Queries;
using BidSight.Application.Queries.Dtos;
using Microsoft.EntityFrameworkCore;

namespace BidSight.Infrastructure.Queries;

public class RessourceQuery(ReadModelDbContext dbContext) : IRessourceQuery
{
    public Task<List<RessourceDto>> GetRessourcesForProvider(string providerId)
    {
        var ressorces = dbContext.Resources.Where(r => r.ProviderId == providerId).AsNoTracking()
            .Select(r => new RessourceDto
            {
                ResourceId =  r.ResourceId,
                Date =  r.Date,
                ProviderId =  r.ProviderId,
                Latitude =   r.Latitude,
                Longitude =   r.Longitude,
                SimpleBids =  r.SimpleBids,
                TechnicalLinkedBids = r.TechnicalLinkedBids,
                MultipartBids =  r.MultipartBids,
                ExclusiveBids =  r.ExclusiveBids
            }).ToListAsync();
        
        return ressorces;
    }
}