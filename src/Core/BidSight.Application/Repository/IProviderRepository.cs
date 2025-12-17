using BidSight.Application.Actors.BalancingServiceProviderActors.Commands;

namespace BidSight.Application.Repository;

public interface IProviderRepository
{
    void ProjectProviderEvent(DocumentProcessed evt);
    void SaveChanges();
}