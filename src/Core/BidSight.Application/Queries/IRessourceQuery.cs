using BidSight.Application.Queries.Dtos;

namespace BidSight.Application.Queries;

public interface IRessourceQuery
{
    Task<List<RessourceDto>> GetRessourcesForProvider(string providerId);
}