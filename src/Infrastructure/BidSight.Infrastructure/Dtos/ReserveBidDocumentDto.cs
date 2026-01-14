using System.Xml.Serialization;

namespace BidSight.Infrastructure.Dtos;

[XmlRoot("ReserveBid_MarketDocument", Namespace = "urn:ediel.org:7:reservebiddocument:7:4:1")]
public class ReserveBidDocumentDto
{
    [XmlElement("sender_MarketParticipant.mRID", Namespace = "urn:ediel.org:7:reservebiddocument:7:4:1")]
    public string SenderMarketParticipantId { get; set; } = "";
    
    [XmlElement("reserveBid_Period.timeInterval", Namespace = "urn:ediel.org:7:reservebiddocument:7:4:1")]
    public TimeIntervalDto ReserveBidPeriod { get; set; } = new();

    [XmlElement("Bid_TimeSeries", Namespace = "urn:ediel.org:7:reservebiddocument:7:4:1")]
    public List<BidTimeSeriesDto> BidTimeSeries { get; set; } = [];
}

public class TimeIntervalDto
{
    [XmlElement("start", Namespace = "urn:ediel.org:7:reservebiddocument:7:4:1")]
    public string Start { get; set; } = "";
    
    [XmlElement("end", Namespace = "urn:ediel.org:7:reservebiddocument:7:4:1")]
    public string End { get; set; } = "";
}

public class BidTimeSeriesDto
{
    [XmlElement("registeredResource.mRID", Namespace = "urn:ediel.org:7:reservebiddocument:7:4:1")]
    public string RegisteredResourceId { get; set; } = "";

    [XmlElement("linkedBidsIdentification", Namespace = "urn:ediel.org:7:reservebiddocument:7:4:1")]
    public string? TechnicalLinkedBidsIdentification { get; set; } = "";
    
    [XmlElement("multipartBidIdentification", Namespace = "urn:ediel.org:7:reservebiddocument:7:4:1")]
    public string? MultipartBidIdentification { get; set; } = "";
    
    [XmlElement("exclusiveBidsIdentification", Namespace = "urn:ediel.org:7:reservebiddocument:7:4:1")]
    public string? ExclusiveBidsIdentification { get; set; } = "";


    [XmlElement("Period", Namespace = "urn:ediel.org:7:reservebiddocument:7:4:1")]
    public PeriodDto Period { get; set; } = new();
}

public class PeriodDto
{
    [XmlElement("timeInterval")]
    public TimeIntervalDto TimeInterval { get; set; } = new();
}