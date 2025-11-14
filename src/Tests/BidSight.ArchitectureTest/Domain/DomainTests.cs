using System.Reflection;
using BidSight.Domain;
using FluentAssertions;
using NetArchTest.Rules;

namespace BidSight.ArchitectureTest.Domain;

public sealed class DomainTests : BaseTest
{
    [Fact]
    public void Entities_Should_HavePrivateParameterlessConstructor()
    {
        var entityTypes = Types.InAssembly(DomainAssembly)
            .That()
            //TODO Skal ændres til Domain Base klasse når den er oprettet
            .Inherit(typeof(TargetDomain))
            .GetTypes();
        
        var failingTypes = new List<Type>();
        foreach (var entityType in entityTypes)
        {
            var constructors = entityType.GetConstructors(
                BindingFlags.NonPublic |
                BindingFlags.Instance);
            if (!constructors.Any(c => c.IsPrivate && c.GetParameters().Length == 0))
            {
                failingTypes.Add(entityType);
            }

            failingTypes.Should().BeEmpty();
        }
    }
    
    [Fact]
    public void Entities_Should_Have_PrivateSetter()
    {
        var entityTypes = Types.InAssembly(DomainAssembly)
            .That()
            .AreClasses()
            .And()
            //TODO Skal ændres til Domain Base klasse når den er oprettet
            .Inherit(typeof(TargetDomain))
            .GetTypes();

        foreach (var entityType in entityTypes)
        {
            var properties = entityType.GetProperties();
            foreach (var property in properties)
            {
                if (property.CanWrite)
                {
                    property.SetMethod.Should().NotBeNull()
                        .And.Match(setMethod => setMethod.IsPrivate || setMethod.IsFamily || setMethod.IsFamilyOrAssembly,
                            $"{property.Name} should have a private or protected setter.", property.DeclaringType?.FullName);
                }
            }
        }
    }
}