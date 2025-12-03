namespace BidSight.Application.Actors.AnleagActor;

public record DocumentProcessedByBSR(string AnlaegId, string AktoerId, string DocumentId, DateTimeOffset ProcessedAt);