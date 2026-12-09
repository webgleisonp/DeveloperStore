using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Entities;

public sealed class Payment : AggregateRoot
{
    private Payment() { }

    private Payment(Guid id) : base(id) { }

    public Guid OrderId { get; private set; }
    public string IdempotencyKey { get; private set; } = null!;
    public PaymentMethod Method { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string? GatewayTransactionId { get; private set; }
    public string? FailureReason { get; private set; }

    public static Result<Payment> Create(
        Guid orderId,
        string? idempotencyKey,
        PaymentMethod method,
        decimal amount)
    {
        if (orderId == Guid.Empty)
            return Result.Failure<Payment>(DomainErrors.Payment.OrderIdRequired);

        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return Result.Failure<Payment>(DomainErrors.Payment.IdempotencyKeyRequired);

        if (!Enum.IsDefined(method))
            return Result.Failure<Payment>(DomainErrors.Payment.MethodInvalid);

        if (amount <= 0)
            return Result.Failure<Payment>(DomainErrors.Payment.AmountInvalid);

        return Result.Success(new Payment(Guid.NewGuid())
        {
            OrderId = orderId,
            IdempotencyKey = idempotencyKey.Trim(),
            Method = method,
            Amount = amount,
            Status = PaymentStatus.Processing
        });
    }

    public Result MarkAwaitingPayment(string? gatewayTransactionId = null)
    {
        if (Status != PaymentStatus.Processing)
            return Result.Failure(DomainErrors.Payment.InvalidStatusTransition);

        if (!string.IsNullOrWhiteSpace(gatewayTransactionId))
            GatewayTransactionId = gatewayTransactionId.Trim();

        Status = PaymentStatus.AwaitingPayment;
        return Result.Success();
    }

    public Result Approve(string? gatewayTransactionId)
    {
        if (Status is not (PaymentStatus.Processing or PaymentStatus.AwaitingPayment))
            return Result.Failure(DomainErrors.Payment.InvalidStatusTransition);

        if (string.IsNullOrWhiteSpace(gatewayTransactionId))
            return Result.Failure(DomainErrors.Payment.GatewayTransactionIdRequired);

        GatewayTransactionId = gatewayTransactionId.Trim();
        FailureReason = null;
        Status = PaymentStatus.Approved;
        return Result.Success();
    }

    public Result Refuse(string? failureReason)
    {
        if (Status is not (PaymentStatus.Processing or PaymentStatus.AwaitingPayment))
            return Result.Failure(DomainErrors.Payment.InvalidStatusTransition);

        if (string.IsNullOrWhiteSpace(failureReason))
            return Result.Failure(DomainErrors.Payment.FailureReasonRequired);

        FailureReason = failureReason.Trim();
        Status = PaymentStatus.Refused;
        return Result.Success();
    }

    public Result Refund()
    {
        if (Status != PaymentStatus.Approved)
            return Result.Failure(DomainErrors.Payment.InvalidStatusTransition);

        Status = PaymentStatus.Refunded;
        return Result.Success();
    }
}
