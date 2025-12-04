namespace BidSight.Application.Actors.BalancingServiceProviderActor.Commands;

public record DocumentProcessed(string ProviderId, string DocumentId, DateTimeOffset ProcessedAt);