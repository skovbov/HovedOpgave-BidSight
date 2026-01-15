using BidSight.Application.Actors.Shared.Models;

namespace BidSight.Application.Actors.BalancingServiceProviderActors.Commands;

public record DocumentProcessed(string ProviderId, string DocumentId, BidTypeCounts BidTypeCounts, DateOnly Date, DateTimeOffset ProcessedAt);