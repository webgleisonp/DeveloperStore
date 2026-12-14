using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.Errors;

namespace DeveloperStore.Domain.Tests.Entities;

public sealed class CartTests
{
    [Fact]
    public void CreateUsesCustomerIdAndStartsActive()
    {
        var customerId = Guid.NewGuid();

        var result = Cart.Create(customerId, DateTime.UtcNow);

        Assert.True(result.IsSuccess);
        Assert.Equal(customerId, result.Value.CustomerId);
        Assert.Equal(CartStatus.Active, result.Value.Status);
        Assert.Empty(result.Value.CartItems);
    }

    [Fact]
    public void CloseTransitionsToClosedAndRejectsNewItems()
    {
        var cart = Cart.Create(Guid.NewGuid(), DateTime.UtcNow).Value;

        Assert.True(cart.Close().IsSuccess);
        Assert.Equal(CartStatus.Closed, cart.Status);

        var product = Product.Create("Item", 10m, "Description", "Category", "image.jpg", null).Value;
        var item = CartItem.Create(product, 1).Value;
        Assert.True(cart.AddItem(item).IsFailure);
    }

    [Fact]
    public void RejectsDuplicateProductAndAcceptsDifferentProduct()
    {
        var cart = Cart.Create(Guid.NewGuid(), DateTime.UtcNow).Value;
        var firstProduct = Product.Create("First", 10m, "Description", "Category", "image.jpg", null).Value;
        var secondProduct = Product.Create("Second", 20m, "Description", "Category", "image.jpg", null).Value;

        Assert.True(cart.AddItem(CartItem.Create(firstProduct, 1).Value).IsSuccess);
        Assert.True(cart.AddItem(CartItem.Create(secondProduct, 1).Value).IsSuccess);

        var duplicateResult = cart.AddItem(CartItem.Create(firstProduct, 2).Value);
        Assert.True(duplicateResult.IsFailure);
        Assert.Equal(DomainErrors.CartItem.CartItemExists, duplicateResult.Error);
    }
}
