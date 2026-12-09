namespace DeveloperStore.Domain.Enums;

public enum PaymentStatus
{
    Processing = 0,
    AwaitingPayment = 1,
    Approved = 2,
    Refused = 3,
    Refunded = 4
}
