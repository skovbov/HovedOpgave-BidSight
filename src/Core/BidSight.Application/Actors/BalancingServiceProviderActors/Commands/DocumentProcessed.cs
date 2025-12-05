namespace BidSight.Application.Actors.BalancingServiceProviderActors.Commands;

public record DocumentProcessed(string ProviderId, string DocumentId, DateTimeOffset ProcessedAt);