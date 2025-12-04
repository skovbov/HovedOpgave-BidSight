namespace BidSight.Application.Actors.BalancingServiceResourceActor.Commands;

public record DocumentProcessed(string AnlaegId, string AktoerId, string DocumentId, DateTimeOffset ProcessedAt);