using Akka.Persistence.Query;

namespace BidSight.Application.Actors.Projections.Commands;

public record ProjectionState(Offset LastOffset);