using BidSight.Application.Queries;
using BidSight.Application.Queries.Dtos;
using Microsoft.EntityFrameworkCore;

namespace BidSight.Infrastructure.Queries;

public class ProviderQuery(ReadModelDbContext dbContext) : IProviderQuery
{
    public async Task<List<ProviderDto>> GetAllProviders()
    {
        var providers = await dbContext.Providers.AsNoTracking().Select(x => new ProviderDto
        {
            ProviderId = x.ProviderId,
            Date = x.Date,
            SimpleBids = x.SimpleBids,
            ExclusiveBids = x.ExclusiveBids,
            TechnicalLinkedBids = x.TechnicalLinkedBids,
            MultipartBids = x.MultipartBids
        }).ToListAsync();

        return providers;
    }
}