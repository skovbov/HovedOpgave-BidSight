using BidSight.Application.Actors.Shared.Models;

namespace BidSight.Application.Actors.BalancingServiceResourceActors.Commands;

public record DocumentProcessed(string RessourceId, string ProviderId, string DocumentId, BidTypeCounts BidTypeCounts, GeoLocationData Location, DateOnly Date, DateTimeOffset ProcessedAt);

public record GeoLocationData(decimal Longitude, decimal Latitude);