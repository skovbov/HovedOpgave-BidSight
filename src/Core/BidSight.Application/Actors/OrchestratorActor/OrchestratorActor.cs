using Akka.Actor;
using BidSight.Application.Storage;
namespace BidSight.Application.Actors.OrchestratorActor;

public class OrchestratorActor : ReceiveActor   
{
    private readonly IS3DocumentService _s3DocumentService;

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
        // TODO : Process the fetched document content
        
        var aktoerActor = GetOrCreateAktoerActor(msg.Content.AktorId);
        
        aktoerActor.Tell(msg);
    }
    
    private IActorRef GetOrCreateAktoerActor(string aktoerId)
    {
        var actorName = $"AktoerActor-{aktoerId}";
        var child = Context.Child(actorName);

        if (child.IsNobody())
        {
            var props = Props.Create(() => new AktoerActor.AktoerActor(aktoerId));
            child = Context.ActorOf(props, actorName);
        }
        
        return child;
    }
}