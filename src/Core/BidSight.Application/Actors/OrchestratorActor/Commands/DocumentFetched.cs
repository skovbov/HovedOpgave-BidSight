using BidSight.Application.Storage;

namespace BidSight.Application.Actors.OrchestratorActor;

public record DocumentFetched(string DocumentId, DocumentResult Content);