using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Entities;

public sealed class Shipping : AggregateRoot
{
    private Shipping() { }

    private Shipping(Guid id) : base(id) { }

    public Guid OrderId { get; private set; }
    public string? Carrier { get; private set; }
    public string? TrackingCode { get; private set; }
    public ShippingStatus Status { get; private set; }
    public DateTimeOffset? ShippedAt { get; private set; }
    public DateTimeOffset? DeliveredAt { get; private set; }

    public static Result<Shipping> Create(Guid orderId)
    {
        if (orderId == Guid.Empty)
            return Result.Failure<Shipping>(DomainErrors.Shipping.OrderIdRequired);

        return Result.Success(new Shipping(Guid.NewGuid())
        {
            OrderId = orderId,
            Status = ShippingStatus.Preparing
        });
    }

    public Result Dispatch(string? carrier, string? trackingCode, DateTimeOffset shippedAt)
    {
        if (Status != ShippingStatus.Preparing)
            return Result.Failure(DomainErrors.Shipping.InvalidStatusTransition);

        if (string.IsNullOrWhiteSpace(carrier))
            return Result.Failure(DomainErrors.Shipping.CarrierRequired);

        if (string.IsNullOrWhiteSpace(trackingCode))
            return Result.Failure(DomainErrors.Shipping.TrackingCodeRequired);

        if (shippedAt == default)
            return Result.Failure(DomainErrors.Shipping.ShippedAtRequired);

        Carrier = carrier.Trim();
        TrackingCode = trackingCode.Trim();
        ShippedAt = shippedAt;
        Status = ShippingStatus.Shipped;
        return Result.Success();
    }

    public Result MarkDeliveryAttemptFailed()
    {
        if (Status is not (ShippingStatus.Shipped or ShippingStatus.DeliveryAttemptFailed))
            return Result.Failure(DomainErrors.Shipping.InvalidStatusTransition);

        Status = ShippingStatus.DeliveryAttemptFailed;
        return Result.Success();
    }

    public Result MarkDelivered(DateTimeOffset deliveredAt)
    {
        if (Status is not (ShippingStatus.Shipped or ShippingStatus.DeliveryAttemptFailed))
            return Result.Failure(DomainErrors.Shipping.InvalidStatusTransition);

        if (deliveredAt == default)
            return Result.Failure(DomainErrors.Shipping.DeliveredAtRequired);

        DeliveredAt = deliveredAt;
        Status = ShippingStatus.Delivered;
        return Result.Success();
    }

    public Result MarkReturned()
    {
        if (Status is not (ShippingStatus.Shipped or ShippingStatus.DeliveryAttemptFailed))
            return Result.Failure(DomainErrors.Shipping.InvalidStatusTransition);

        Status = ShippingStatus.Returned;
        return Result.Success();
    }

    public Result MarkLost()
    {
        if (Status is not (ShippingStatus.Shipped or ShippingStatus.DeliveryAttemptFailed))
            return Result.Failure(DomainErrors.Shipping.InvalidStatusTransition);

        Status = ShippingStatus.Lost;
        return Result.Success();
    }
}
