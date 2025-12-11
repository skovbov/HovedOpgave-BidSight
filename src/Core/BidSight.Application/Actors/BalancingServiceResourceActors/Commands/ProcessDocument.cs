using BidSight.Domain.Entities;

namespace BidSight.Application.Actors.BalancingServiceResourceActors.Commands;

public record ProcessDocument(string DocumentId, string ProviderId, Bid Bid);