using BidSight.Domain.Entities;
using FluentResults;

namespace BidSight.Application.Parsers;

public interface IReserveBidXmlParser
{
    public Result<ReserveBidDocument> Parse(string xmlContent);
}