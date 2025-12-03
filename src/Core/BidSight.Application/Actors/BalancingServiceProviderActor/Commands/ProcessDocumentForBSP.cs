using BidSight.Application.Storage;

namespace BidSight.Application.Actors.AktoerActor;

public record ProcessDocumentForBSP(string DocumentId, DocumentResult Content);