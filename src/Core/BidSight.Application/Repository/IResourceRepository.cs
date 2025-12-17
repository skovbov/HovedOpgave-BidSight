using BidSight.Application.Actors.BalancingServiceResourceActors.Commands;

namespace BidSight.Application.Repository;

public interface IResourceRepository
{
    void ProjectResourceEvent(DocumentProcessed evt);
    void SaveChanges();
}