using Akka.Actor;
using BidSight.Application.Actors.AktoerActor;
using BidSight.Application.Storage;
namespace BidSight.Application.Actors.OrchestratorActor;

public class OrchestratorActor : ReceiveActor   
{
    private readonly IS3DocumentService _s3DocumentService;
    //private readonly ILoggingAdapter _log = Context.GetLogger(); //TODO TILFØJ LOGGING??

    public OrchestratorActor(IS3DocumentService s3DocumentService)
    {
        _s3DocumentService = s3DocumentService;
        
        Receive<ProcessDocumentId>(cmd => HandleProcessDocumentId(cmd));
        Receive<DocumentFetched>(msg => HandleDocumentFetched(msg));
    }
    
    private void HandleProcessDocumentId(ProcessDocumentId cmd)
    {
        _s3DocumentService.GetDocumentAsync(cmd.DocumentId)
            .ContinueWith(task => new DocumentFetched(
                DocumentId: cmd.DocumentId,
                Content: task.Result))
            .PipeTo(Self);
    }
    
    private void HandleDocumentFetched(DocumentFetched msg)
    {
        var aktoerActor = GetOrCreateBSPActor(msg.Content.AktorId);
        
        aktoerActor.Tell(new ProcessDocumentForBSP(msg.DocumentId, msg.Content));
    }
    
    private IActorRef GetOrCreateBSPActor(string aktoerId)
    {
        var actorName = $"BalancingSerivceProvider-{aktoerId}";
        var child = Context.Child(actorName);

        if (child.IsNobody())
        {
            var props = Props.Create(() => new BalancingServiceProviderActor(aktoerId));
            child = Context.ActorOf(props, actorName);
        }
        
        return child;
    }
}