using BidSight.Application.Storage;

namespace BidSight.Application.Actors.BalancingServiceProviderActors.Commands;

public record ProcessDocument(string DocumentId, DocumentResult Content);