using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Application.Tests.Domain;

public sealed class DomainInvariantTests
{
    [Fact]
    public void NameFactoryRejectsMissingOrRepeatedNames()
    {
        Assert.True(Name.Create("", "Doe").IsFailure);
        Assert.True(Name.Create("John", "John").IsFailure);
        Assert.True(Name.Create("John", "Doe").IsSuccess);
    }

    [Fact]
    public void AddressFactoryRequiresAddressFields()
    {
        Assert.True(Address.Create("", "Main", 1, "12345").IsFailure);
        Assert.True(Address.Create("Town", "Main", 0, "12345").IsFailure);
        Assert.True(Address.Create("Town", "Main", 1, "12345").IsSuccess);
    }

    [Fact]
    public void UserAndProductFactoriesRejectInvalidFields()
    {
        var name = Name.Create("John", "Doe").Value;
        var address = Address.Create("Town", "Main", 1, "12345").Value;
        Assert.True(User.Create("bad-email", "username1", "password1", name, address, "555", Status.Active, Role.Client).IsFailure);
        var user = User.Create("john@example.test", "username1", "password1", name, address, "555", Status.Active, Role.Client).Value;
        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.True(Product.Create("Item", 0, "Description", "Category", "image.jpg", null).IsFailure);
        Assert.NotEqual(Guid.Empty, Product.Create("Item", 1, "Description", "Category", "image.jpg", null).Value.Id);
    }

    [Fact]
    public void FailedSettersLeaveEntityValuesUnchanged()
    {
        var product = Product.Create("Item", 10, "Description", "Category", "image.jpg", null).Value;

        Assert.True(product.SetPrice(0).IsFailure);
        Assert.Equal(10, product.Price);
        Assert.True(product.SetTitle(" ").IsFailure);
        Assert.Equal("Item", product.Title);
    }

    [Theory]
    [InlineData(4, 100, 100)]
    [InlineData(5, 100, 90)]
    [InlineData(10, 100, 80)]
    [InlineData(20, 100, 80)]
    public void CartItemFactoryValidatesAndAppliesCurrentDiscount(int quantity, decimal price, decimal expected)
    {
        var item = CartItem.Create(Guid.NewGuid(), Guid.NewGuid(), quantity, price);

        Assert.True(item.IsSuccess);
        Assert.NotEqual(Guid.Empty, item.Value.Id);
        Assert.Equal(expected, item.Value.Price);
        Assert.True(CartItem.Create(Guid.NewGuid(), Guid.NewGuid(), 0, price).IsFailure);
        Assert.True(CartItem.Create(Guid.NewGuid(), Guid.NewGuid(), quantity, 0).IsFailure);
    }
}
