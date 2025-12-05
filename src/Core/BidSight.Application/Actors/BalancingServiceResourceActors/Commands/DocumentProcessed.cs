namespace BidSight.Application.Actors.BalancingServiceResourceActors.Commands;

public record DocumentProcessed(string AnlaegId, string AktoerId, string DocumentId, DateTimeOffset ProcessedAt);