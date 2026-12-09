using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Domain.Tests.Entities;

public sealed class OrderTests
{
    private static Address CreateValidAddress() =>
        Address.Create("São Paulo", "Rua Augusta", 500, "01305-000").Value;

    private static OrderItem CreateValidItem(int qty = 2, decimal price = 50m) =>
        OrderItem.Create(Guid.NewGuid(), qty, price).Value;

    [Fact]
    public void Create_WithValidData_ShouldStartOpenAndCalculateTotal()
    {
        var item1 = CreateValidItem(2, 50m);
        var item2 = CreateValidItem(1, 25.50m);

        var result = Order.Create(Guid.NewGuid(), Guid.NewGuid(), CreateValidAddress(), [item1, item2]);

        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Open, result.Value.Status);
        Assert.Equal(125.50m, result.Value.TotalAmount);
        Assert.Equal(2, result.Value.OrderItems.Count);
        Assert.All(result.Value.OrderItems, i => Assert.Equal(result.Value.Id, i.OrderId));
    }

    [Fact]
    public void Create_WithEmptyItems_ShouldFail()
    {
        var result = Order.Create(Guid.NewGuid(), Guid.NewGuid(), CreateValidAddress(), []);

        Assert.True(result.IsFailure);
        Assert.Equal(DomainErrors.Order.ItemsRequired, result.Error);
    }

    [Fact]
    public void Create_WithNullShippingAddress_ShouldFail()
    {
        var result = Order.Create(Guid.NewGuid(), Guid.NewGuid(), null, [CreateValidItem()]);

        Assert.True(result.IsFailure);
        Assert.Equal(DomainErrors.Order.ShippingAddressRequired, result.Error);
    }

    [Fact]
    public void OrderItemCreate_WithInvalidQuantityOrPrice_ShouldFail()
    {
        var badQty = OrderItem.Create(Guid.NewGuid(), 0, 10m);
        var badPrice = OrderItem.Create(Guid.NewGuid(), 1, 0m);

        Assert.True(badQty.IsFailure);
        Assert.Equal(DomainErrors.OrderItem.QuantityInvalid, badQty.Error);
        Assert.True(badPrice.IsFailure);
        Assert.Equal(DomainErrors.OrderItem.UnitPriceInvalid, badPrice.Error);
    }

    [Fact]
    public void Lifecycle_HappyPath_ShouldReachCompleted()
    {
        var order = Order.Create(Guid.NewGuid(), Guid.NewGuid(), CreateValidAddress(), [CreateValidItem()]).Value;

        Assert.True(order.StartPaymentProcessing().IsSuccess);
        Assert.Equal(OrderStatus.PaymentProcessing, order.Status);

        Assert.True(order.MarkAsPaid().IsSuccess);
        Assert.Equal(OrderStatus.Paid, order.Status);

        Assert.True(order.StartShipping().IsSuccess);
        Assert.Equal(OrderStatus.Shipping, order.Status);

        Assert.True(order.Complete().IsSuccess);
        Assert.Equal(OrderStatus.Completed, order.Status);
    }

    [Fact]
    public void Cancel_FromOpenOrAwaitingPayment_ShouldSucceed()
    {
        var openOrder = Order.Create(Guid.NewGuid(), Guid.NewGuid(), CreateValidAddress(), [CreateValidItem()]).Value;
        Assert.True(openOrder.Cancel().IsSuccess);
        Assert.Equal(OrderStatus.Canceled, openOrder.Status);

        var awaitingOrder = Order.Create(Guid.NewGuid(), Guid.NewGuid(), CreateValidAddress(), [CreateValidItem()]).Value;
        awaitingOrder.StartPaymentProcessing();
        awaitingOrder.MarkAwaitingPayment();
        Assert.True(awaitingOrder.Cancel().IsSuccess);
        Assert.Equal(OrderStatus.Canceled, awaitingOrder.Status);
    }

    [Fact]
    public void Cancel_FromPaymentProcessingOrPaid_ShouldFailWithoutChangingStatus()
    {
        var order = Order.Create(Guid.NewGuid(), Guid.NewGuid(), CreateValidAddress(), [CreateValidItem()]).Value;
        order.StartPaymentProcessing();

        var cancelProcessing = order.Cancel();
        Assert.True(cancelProcessing.IsFailure);
        Assert.Equal(DomainErrors.Order.CannotCancelOrder, cancelProcessing.Error);
        Assert.Equal(OrderStatus.PaymentProcessing, order.Status);

        order.MarkAsPaid();
        var cancelPaid = order.Cancel();
        Assert.True(cancelPaid.IsFailure);
        Assert.Equal(DomainErrors.Order.CannotCancelOrder, cancelPaid.Error);
        Assert.Equal(OrderStatus.Paid, order.Status);
    }

    [Fact]
    public void InvalidTransition_OpenToComplete_ShouldFailWithoutChangingStatus()
    {
        var order = Order.Create(Guid.NewGuid(), Guid.NewGuid(), CreateValidAddress(), [CreateValidItem()]).Value;

        var result = order.Complete();

        Assert.True(result.IsFailure);
        Assert.Equal(DomainErrors.Order.InvalidStatusTransition, result.Error);
        Assert.Equal(OrderStatus.Open, order.Status);
    }
}
