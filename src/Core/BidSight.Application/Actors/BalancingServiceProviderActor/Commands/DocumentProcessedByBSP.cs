namespace BidSight.Application.Actors.AktoerActor;

public record DocumentProcessedByBSP(string AktoerId, string DocumentId, DateTimeOffset ProcessedAt);