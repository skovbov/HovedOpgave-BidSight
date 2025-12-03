namespace BidSight.Application.Actors.AktoerActor;

public record DocumentProcessedByAktoer(string AktoerId, string DocumentId, DateTimeOffset ProcessedAt);