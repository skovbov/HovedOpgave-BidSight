using BidSight.Application.Actors.BalancingServiceResourceActors.Models;

namespace BidSight.Application.Actors.BalancingServiceResourceActors.Commands;

public record DocumentProcessed(string RessourceId, string ProviderId, string DocumentId, BidType BidType, GeoLocationData Location, DateOnly Date, DateTimeOffset ProcessedAt);

public record GeoLocationData(decimal Longitude, decimal Latitude);