namespace DeveloperStore.Domain.Enums;

public enum OrderStatus
{
    Open = 0,
    PaymentProcessing = 1,
    AwaitingPayment = 2,
    Paid = 3,
    Shipping = 4,
    Completed = 5,
    Canceled = 6
}
