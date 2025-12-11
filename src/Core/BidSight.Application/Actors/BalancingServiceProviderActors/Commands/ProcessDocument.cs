using BidSight.Domain.Entities;

namespace BidSight.Application.Actors.BalancingServiceProviderActors.Commands;

public record ProcessDocument(string DocumentId, ReserveBidDocument Document);