using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Domain.Tests.Entities;

public sealed class CartItemAndValueObjectTests
{
    [Theory]
    [InlineData(1, 100, 100)]
    [InlineData(5, 100, 90)]
    [InlineData(10, 100, 80)]
    [InlineData(20, 100, 80)]
    public void CartItemPreservesDiscountRules(int quantity, decimal price, decimal expected)
    {
        var result = CartItem.Create(Guid.NewGuid(), Guid.NewGuid(), quantity, price);

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value.Price);
    }

    [Fact]
    public void CartItemRejectsInvalidQuantityAndPrice()
    {
        Assert.True(CartItem.Create(Guid.NewGuid(), Guid.NewGuid(), 0, 10m).IsFailure);
        Assert.True(CartItem.Create(Guid.NewGuid(), Guid.NewGuid(), 21, 10m).IsFailure);
        Assert.True(CartItem.Create(Guid.NewGuid(), Guid.NewGuid(), 1, 0m).IsFailure);
    }

    [Fact]
    public void NameAndAddressRemainValidatedValueObjects()
    {
        Assert.True(Name.Create("", "Doe").IsFailure);
        Assert.True(Name.Create("John", "John").IsFailure);
        Assert.True(Name.Create("John", "Doe").IsSuccess);

        Assert.True(Address.Create("", "Main", 1, "12345").IsFailure);
        Assert.True(Address.Create("Town", "Main", 0, "12345").IsFailure);
        Assert.True(Address.Create("Town", "Main", 1, "12345").IsSuccess);
    }
}
