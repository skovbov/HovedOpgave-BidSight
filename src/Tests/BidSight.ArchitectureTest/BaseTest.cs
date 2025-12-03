using System.Reflection;
using BidSight.Application.Actors;
using BidSight.Application.Actors.OrchestratorActor;
using BidSight.Domain;
using BidSight.Infrastructure;

namespace BidSight.ArchitectureTest;

public abstract class BaseTest
{
    protected static readonly Assembly DomainAssembly = typeof(TargetDomain).Assembly;
    protected static readonly Assembly ApplicationAssembly = typeof(OrchestratorActor).Assembly;
    protected static readonly Assembly InfrastructureAssembly = typeof(TargetInfrastructure).Assembly;
    protected static readonly Assembly PresentationAssembly = typeof(Program).Assembly;
}