using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.Errors;

namespace DeveloperStore.Domain.Tests.Entities;

public sealed class ShippingTests
{
    [Fact]
    public void Create_WithValidOrderId_ShouldStartPreparing()
    {
        var orderId = Guid.NewGuid();
        var result = Shipping.Create(orderId);

        Assert.True(result.IsSuccess);
        Assert.Equal(orderId, result.Value.OrderId);
        Assert.Equal(ShippingStatus.Preparing, result.Value.Status);
    }

    [Fact]
    public void Dispatch_WithoutCarrierOrTrackingCode_ShouldFail()
    {
        var shipping = Shipping.Create(Guid.NewGuid()).Value;

        var noCarrier = shipping.Dispatch("", "TRK123", DateTimeOffset.UtcNow);
        var noTracking = shipping.Dispatch("Correios", "  ", DateTimeOffset.UtcNow);

        Assert.True(noCarrier.IsFailure);
        Assert.Equal(DomainErrors.Shipping.CarrierRequired, noCarrier.Error);
        Assert.True(noTracking.IsFailure);
        Assert.Equal(DomainErrors.Shipping.TrackingCodeRequired, noTracking.Error);
        Assert.Equal(ShippingStatus.Preparing, shipping.Status);
    }

    [Fact]
    public void Dispatch_AndDeliver_ShouldRecordTimestampsAndTransitions()
    {
        var shipping = Shipping.Create(Guid.NewGuid()).Value;
        var shippedAt = DateTimeOffset.UtcNow;
        var deliveredAt = shippedAt.AddDays(2);

        Assert.True(shipping.Dispatch("Correios", "BR123456", shippedAt).IsSuccess);
        Assert.Equal(ShippingStatus.Shipped, shipping.Status);
        Assert.Equal(shippedAt, shipping.ShippedAt);

        Assert.True(shipping.MarkDeliveryAttemptFailed().IsSuccess);
        Assert.Equal(ShippingStatus.DeliveryAttemptFailed, shipping.Status);

        Assert.True(shipping.MarkDelivered(deliveredAt).IsSuccess);
        Assert.Equal(ShippingStatus.Delivered, shipping.Status);
        Assert.Equal(deliveredAt, shipping.DeliveredAt);
    }

    [Fact]
    public void MarkDelivered_BeforeShipped_ShouldFail()
    {
        var shipping = Shipping.Create(Guid.NewGuid()).Value;

        var result = shipping.MarkDelivered(DateTimeOffset.UtcNow);

        Assert.True(result.IsFailure);
        Assert.Equal(DomainErrors.Shipping.InvalidStatusTransition, result.Error);
        Assert.Equal(ShippingStatus.Preparing, shipping.Status);
    }

    [Fact]
    public void MarkReturnedAndLost_FromShipped_ShouldSucceed()
    {
        var s1 = Shipping.Create(Guid.NewGuid()).Value;
        s1.Dispatch("Jadlog", "JD001", DateTimeOffset.UtcNow);
        Assert.True(s1.MarkReturned().IsSuccess);
        Assert.Equal(ShippingStatus.Returned, s1.Status);

        var s2 = Shipping.Create(Guid.NewGuid()).Value;
        s2.Dispatch("Jadlog", "JD002", DateTimeOffset.UtcNow);
        Assert.True(s2.MarkLost().IsSuccess);
        Assert.Equal(ShippingStatus.Lost, s2.Status);
    }
}
