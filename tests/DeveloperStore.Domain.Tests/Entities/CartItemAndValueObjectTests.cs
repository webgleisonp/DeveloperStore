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
        var product = Product.Create("Item", price, "Description", "Category", "image.jpg", null).Value;
        var result = CartItem.Create(product, quantity);

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value.Price);
    }

    [Fact]
    public void CartItemRejectsInvalidQuantityAndPrice()
    {
        var product = Product.Create("Item", 10m, "Description", "Category", "image.jpg", null).Value;
        Assert.True(CartItem.Create(product, 0).IsFailure);
        Assert.True(CartItem.Create(product, 21).IsFailure);
        Assert.True(CartItem.Create(null, 1).IsFailure);

        var invalidProduct = Product.Create("Item", 0m, "Description", "Category", "image.jpg", null);
        Assert.True(invalidProduct.IsFailure);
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
