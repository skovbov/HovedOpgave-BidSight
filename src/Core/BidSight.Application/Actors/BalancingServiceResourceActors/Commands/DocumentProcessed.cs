namespace BidSight.Application.Actors.BalancingServiceResourceActors.Commands;

public record DocumentProcessed(string RessourceId, string ProviderId, string DocumentId, GeoLocationData Location, DateTimeOffset ProcessedAt);

public record GeoLocationData(decimal Longitude, decimal Latitude);