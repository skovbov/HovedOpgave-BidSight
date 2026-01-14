using BidSight.Application.Queries.Dtos;

namespace BidSight.Application.Queries;

public interface IProviderQuery
{
    Task<List<ProviderDto>> GetAllProviders();
}