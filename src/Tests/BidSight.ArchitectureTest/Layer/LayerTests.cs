using FluentAssertions;
using NetArchTest.Rules;

namespace BidSight.ArchitectureTest.Layer;

public class LayerTests : BaseTest
{
    [Fact]
    public void DomainLayer_Should_NotHaveAnyDependencies()
    {
        var result = Types.InAssembly(DomainAssembly)
            .Should()
            .NotHaveDependencyOnAny()
            .GetResult();
        
        result.IsSuccessful.Should().BeTrue();
    }
    
    [Fact]
    public void ApplicationLayer_ShouldOnlyHaveDependencyOn_DomainLayer()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .Should()
            .OnlyHaveDependenciesOn(DomainAssembly.GetName().Name)
            .GetResult();
        
        result.IsSuccessful.Should().BeTrue();
    }
    
    [Fact]
    public void InfrastructureLayer_ShouldNotHaveDependencyOn_PresentationLayer()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .Should()
            .NotHaveDependencyOn(PresentationAssembly.GetName().Name)
            .GetResult();
        result.IsSuccessful.Should().BeTrue();
    }
}