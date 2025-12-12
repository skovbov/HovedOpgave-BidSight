using BidSight.Application.Actors.BalancingServiceProviderActors.Commands;

namespace BidSight.Application.Repository;

public interface IProviderRepository
{
    void ProjectProviderEvent(DocumentProcessed evt);

    void UpdateOffset(string projectionName, long offset);
    void SaveChanges();
    long GetLastOffset(string projectionName); 
}