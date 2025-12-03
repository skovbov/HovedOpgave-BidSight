using BidSight.Application.Storage;

namespace BidSight.Application.Actors.AnleagActor;

public record ProcessDocumentForBSR(string DocumentId, DocumentResult Content);