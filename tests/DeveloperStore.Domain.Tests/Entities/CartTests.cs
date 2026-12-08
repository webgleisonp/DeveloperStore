using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;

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

        var item = CartItem.Create(Guid.NewGuid(), Guid.NewGuid(), 1, 10m).Value;
        Assert.True(cart.AddItem(item).IsFailure);
    }
}
