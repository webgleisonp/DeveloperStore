using System.Reflection;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Tests.Shared;

public sealed class AuditContractTests
{
    [Fact]
    public void EntityImplementsAuditContracts()
    {
        var interfaces = typeof(Entity).GetInterfaces();

        Assert.Contains(typeof(ICreatable), interfaces);
        Assert.Contains(typeof(IUpdatable), interfaces);
        Assert.Contains(typeof(IDeletable), interfaces);
    }

    [Fact]
    public void AuditPropertiesHaveExpectedTypesAndPrivateSetters()
    {
        AssertAuditProperty<ICreatable>(nameof(ICreatable.CreatedAt), typeof(DateTimeOffset));
        AssertAuditProperty<ICreatable>(nameof(ICreatable.CreatedBy), typeof(Guid));
        AssertAuditProperty<IUpdatable>(nameof(IUpdatable.UpdatedAt), typeof(DateTimeOffset?));
        AssertAuditProperty<IUpdatable>(nameof(IUpdatable.UpdatedBy), typeof(Guid?));
        AssertAuditProperty<IDeletable>(nameof(IDeletable.DeletedAt), typeof(DateTimeOffset?));
        AssertAuditProperty<IDeletable>(nameof(IDeletable.DeletedBy), typeof(Guid?));
    }

    [Fact]
    public void EntityDoesNotExposeAuditSetters()
    {
        var names = new[]
        {
            nameof(ICreatable.CreatedAt),
            nameof(ICreatable.CreatedBy),
            nameof(IUpdatable.UpdatedAt),
            nameof(IUpdatable.UpdatedBy),
            nameof(IDeletable.DeletedAt),
            nameof(IDeletable.DeletedBy)
        };

        foreach (var name in names)
        {
            var property = typeof(Entity).GetProperty(name);
            Assert.NotNull(property);
            Assert.True(property!.SetMethod?.IsPrivate == true);
        }
    }

    private static void AssertAuditProperty<TContract>(string name, Type expectedType)
    {
        var property = typeof(TContract).GetProperty(name);
        Assert.NotNull(property);
        Assert.Equal(expectedType, property!.PropertyType);
    }
}
