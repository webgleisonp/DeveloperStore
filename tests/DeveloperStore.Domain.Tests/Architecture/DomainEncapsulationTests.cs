using System.Reflection;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Tests.Architecture;

public sealed class DomainEncapsulationTests
{
    [Theory]
    [InlineData(typeof(Customer))]
    [InlineData(typeof(CustomerAddress))]
    [InlineData(typeof(CustomerContact))]
    [InlineData(typeof(Order))]
    [InlineData(typeof(OrderItem))]
    [InlineData(typeof(Payment))]
    [InlineData(typeof(Shipping))]
    public void NewEntities_ShouldHaveNoPublicConstructorsAndNoPublicSetters(Type entityType)
    {
        Assert.True(entityType.IsSubclassOf(typeof(Entity)));
        Assert.Empty(entityType.GetConstructors(BindingFlags.Public | BindingFlags.Instance));

        foreach (var prop in entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            Assert.True(prop.SetMethod is null || !prop.SetMethod.IsPublic,
                $"Property {entityType.Name}.{prop.Name} must not have a public setter.");
        }
    }

    [Fact]
    public void NewAggregates_ShouldExposeReadOnlyCollections()
    {
        Assert.Equal(typeof(IReadOnlyCollection<CustomerAddress>), typeof(Customer).GetProperty(nameof(Customer.Addresses))!.PropertyType);
        Assert.Equal(typeof(IReadOnlyCollection<CustomerContact>), typeof(Customer).GetProperty(nameof(Customer.Contacts))!.PropertyType);
        Assert.Equal(typeof(IReadOnlyCollection<OrderItem>), typeof(Order).GetProperty(nameof(Order.OrderItems))!.PropertyType);
    }

    [Theory]
    [InlineData(typeof(Customer))]
    [InlineData(typeof(CustomerAddress))]
    [InlineData(typeof(CustomerContact))]
    [InlineData(typeof(Order))]
    [InlineData(typeof(OrderItem))]
    [InlineData(typeof(Payment))]
    [InlineData(typeof(Shipping))]
    public void NewEntities_ShouldImplementAuditContractsAndExposeAuditProperties(Type entityType)
    {
        Assert.True(typeof(ICreatable).IsAssignableFrom(entityType));
        Assert.True(typeof(IUpdatable).IsAssignableFrom(entityType));
        Assert.True(typeof(IDeletable).IsAssignableFrom(entityType));

        string[] expectedAuditProperties =
        [
            nameof(ICreatable.CreatedAt),
            nameof(ICreatable.CreatedBy),
            nameof(IUpdatable.UpdatedAt),
            nameof(IUpdatable.UpdatedBy),
            nameof(IDeletable.DeletedAt),
            nameof(IDeletable.DeletedBy)
        ];

        foreach (var propertyName in expectedAuditProperties)
        {
            var prop = entityType.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            Assert.NotNull(prop);
            Assert.True(prop!.SetMethod is null || !prop.SetMethod.IsPublic,
                $"Audit property {entityType.Name}.{propertyName} must not have a public setter.");
        }
    }
}
