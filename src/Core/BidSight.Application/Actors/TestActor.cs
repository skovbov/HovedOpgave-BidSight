using Akka.Persistence;

namespace BidSight.Application.Actors;

public class TestActor : ReceivePersistentActor
{
    public override string PersistenceId => "test-1";

    public TestActor()
    {
        Recover<string>(_ => { });
    }
}