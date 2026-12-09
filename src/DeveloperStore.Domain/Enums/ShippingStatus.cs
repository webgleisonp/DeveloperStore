namespace DeveloperStore.Domain.Enums;

public enum ShippingStatus
{
    Preparing = 0,
    Shipped = 1,
    DeliveryAttemptFailed = 2,
    Delivered = 3,
    Returned = 4,
    Lost = 5
}
