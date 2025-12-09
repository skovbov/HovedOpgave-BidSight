using BidSight.Domain.Entities;

namespace BidSight.Application.Parsers;

public interface IReserveBidXmlParser
{
    public ReserveBidDocument Parse(string xmlContent);
}