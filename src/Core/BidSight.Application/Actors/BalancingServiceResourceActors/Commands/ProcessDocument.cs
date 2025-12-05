using BidSight.Application.Storage;

namespace BidSight.Application.Actors.BalancingServiceResourceActors.Commands;

public record ProcessDocument(string DocumentId, DocumentResult Content);