using BidSight.Application.Storage;

namespace BidSight.Application.Actors.BalancingServiceProviderActor.Commands;

public record ProcessDocument(string DocumentId, DocumentResult Content);