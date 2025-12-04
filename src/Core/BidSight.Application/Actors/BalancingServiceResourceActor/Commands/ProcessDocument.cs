using BidSight.Application.Storage;

namespace BidSight.Application.Actors.BalancingServiceResourceActor.Commands;

public record ProcessDocument(string DocumentId, DocumentResult Content);