using Akka.Persistence;
using FluentAssertions;
using NetArchTest.Rules;

namespace BidSight.ArchitectureTest.Application;

public class ApplicationTests : BaseTest
{
    [Fact]
    public void Actors_ShouldHave_NameEndingWith_Actor()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .Inherit(typeof(ReceivePersistentActor))
            .Should()
            .HaveNameEndingWith("Actor")
            .GetResult();
        
        result.IsSuccessful.Should().BeTrue();
        
    }
}