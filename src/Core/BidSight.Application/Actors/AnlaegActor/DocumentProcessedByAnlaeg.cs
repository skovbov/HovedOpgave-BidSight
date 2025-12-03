namespace BidSight.Application.Actors.AnleagActor;

public record DocumentProcessedByAnlaeg(string AnlaegId, string AktoerId, string DocumentId, DateTimeOffset ProcessedAt);