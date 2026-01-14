using Akka.Actor;
using BidSight.Application.Actors.BalancingServiceProviderActors;
using BidSight.Application.Actors.BalancingServiceProviderActors.Commands;
using BidSight.Application.Parsers;
using BidSight.Application.Storage;

namespace BidSight.Application.Actors.OrchestratorActor;

public class OrchestratorActor : ReceiveActor   
{
    private readonly IS3DocumentService _s3DocumentService;

    private readonly IReserveBidXmlParser _reserveBidXmlParser;
    //private readonly ILoggingAdapter _log = Context.GetLogger(); //TODO TILFØJ LOGGING??

    public OrchestratorActor(IS3DocumentService s3DocumentService, IReserveBidXmlParser reserveBidXmlParser)
    {
        _s3DocumentService = s3DocumentService;
        _reserveBidXmlParser = reserveBidXmlParser;

        Receive<ProcessDocumentId>(cmd => HandleProcessDocumentId(cmd));
        
        Receive<DocumentFetched>(msg => HandleDocumentFetched(msg));
    }
    
    private void HandleProcessDocumentId(ProcessDocumentId cmd)
    {
        _s3DocumentService.GetDocumentAsync(cmd.DocumentId)
            .ContinueWith(task => new DocumentFetched(
                DocumentId: cmd.DocumentId,
                XmlContent: task.Result.Value))
            .PipeTo(Self);
    }
    
    private void HandleDocumentFetched(DocumentFetched msg)
    {
        var parseResult = _reserveBidXmlParser.Parse(msg.XmlContent);
        
        if(parseResult.IsFailed)
            return;
        
        var document = parseResult.Value;
        
        var childActor = BalancingServiceProviderActor.GetOrCreateActor(Context, document.SenderMarketParticipantId);
        
        childActor.Tell(new ProcessDocument(msg.DocumentId, document));
    }
}