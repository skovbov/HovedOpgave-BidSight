using System.Globalization;
using System.Xml.Serialization;
using BidSight.Application.Parsers;
using BidSight.Domain.Entities;
using BidSight.Infrastructure.Dtos;
using FluentResults;

namespace BidSight.Infrastructure.Parsers;

public class ReserveBidXmlParser : IReserveBidXmlParser
{
    private static readonly XmlSerializer Serializer = new(typeof(ReserveBidDocumentDto));
    
    public Result<ReserveBidDocument> Parse(string xmlContent)
    {
        if(string.IsNullOrEmpty(xmlContent))
            return Result.Fail<ReserveBidDocument>("No xml content provided");

        try
        {
            using var reader = new StringReader(xmlContent);
            var dto = (ReserveBidDocumentDto)Serializer.Deserialize(reader)!;

            var document = MapToDomain(dto);
            
            return Result.Ok(document);
        }
        catch (Exception e)
        {
            return Result.Fail<ReserveBidDocument>(e.Message);
        }
    }
    
    private static ReserveBidDocument MapToDomain(ReserveBidDocumentDto dto)
    {
        var bids = dto.BidTimeSeries
            .Select(b => new Bid(
                ressourceId: b.RegisteredResourceId,
                start: ToDateTimeFromString(b.Period.TimeInterval.Start),
                end: ToDateTimeFromString(b.Period.TimeInterval.End),
                technicalLinkedBidsId: b.TechnicalLinkedBidsIdentification,
                multipartBidsIdentification: b.MultipartBidIdentification,
                exclusiveBidsIdentification: b.ExclusiveBidsIdentification
            ))
            .ToList();

        return new ReserveBidDocument(
            senderMarketParticipantId: dto.SenderMarketParticipantId,
            periodStart: ToDateTimeFromString(dto.ReserveBidPeriod.Start),
            periodEnd: ToDateTimeFromString(dto.ReserveBidPeriod.End),
            bids: bids
        );
    }
    
    private static DateTime ToDateTimeFromString(string dateTimeString)
    {
        return DateTime.ParseExact(dateTimeString,
            "yyyy-MM-ddTHH:mmZ",
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
    }
}