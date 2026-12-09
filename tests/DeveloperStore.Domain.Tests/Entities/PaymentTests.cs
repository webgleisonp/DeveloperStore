using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.Errors;

namespace DeveloperStore.Domain.Tests.Entities;

public sealed class PaymentTests
{
    [Fact]
    public void Create_WithValidData_ShouldStartProcessing()
    {
        var orderId = Guid.NewGuid();
        var result = Payment.Create(orderId, "idem-123", PaymentMethod.CreditCard, 150m);

        Assert.True(result.IsSuccess);
        Assert.Equal(orderId, result.Value.OrderId);
        Assert.Equal("idem-123", result.Value.IdempotencyKey);
        Assert.Equal(PaymentMethod.CreditCard, result.Value.Method);
        Assert.Equal(150m, result.Value.Amount);
        Assert.Equal(PaymentStatus.Processing, result.Value.Status);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Create_WithoutIdempotencyKey_ShouldFail(string? key)
    {
        var result = Payment.Create(Guid.NewGuid(), key, PaymentMethod.Pix, 100m);

        Assert.True(result.IsFailure);
        Assert.Equal(DomainErrors.Payment.IdempotencyKeyRequired, result.Error);
    }

    [Fact]
    public void Create_WithInvalidAmount_ShouldFail()
    {
        var result = Payment.Create(Guid.NewGuid(), "idem-1", PaymentMethod.Boleto, 0m);

        Assert.True(result.IsFailure);
        Assert.Equal(DomainErrors.Payment.AmountInvalid, result.Error);
    }

    [Fact]
    public void Approve_AndRefund_ShouldFollowValidTransitions()
    {
        var payment = Payment.Create(Guid.NewGuid(), "idem-2", PaymentMethod.Pix, 99.90m).Value;

        Assert.True(payment.MarkAwaitingPayment("gw-wait-1").IsSuccess);
        Assert.Equal(PaymentStatus.AwaitingPayment, payment.Status);

        Assert.True(payment.Approve("gw-tx-1").IsSuccess);
        Assert.Equal(PaymentStatus.Approved, payment.Status);
        Assert.Equal("gw-tx-1", payment.GatewayTransactionId);

        Assert.True(payment.Refund().IsSuccess);
        Assert.Equal(PaymentStatus.Refunded, payment.Status);
    }

    [Fact]
    public void Refuse_WithoutReason_ShouldFailAndPreserveStatus()
    {
        var payment = Payment.Create(Guid.NewGuid(), "idem-3", PaymentMethod.CreditCard, 50m).Value;

        var result = payment.Refuse(" ");

        Assert.True(result.IsFailure);
        Assert.Equal(DomainErrors.Payment.FailureReasonRequired, result.Error);
        Assert.Equal(PaymentStatus.Processing, payment.Status);
    }

    [Fact]
    public void Refuse_WithReason_ShouldRecordFailureReason()
    {
        var payment = Payment.Create(Guid.NewGuid(), "idem-4", PaymentMethod.CreditCard, 50m).Value;

        var result = payment.Refuse("Insufficient funds");

        Assert.True(result.IsSuccess);
        Assert.Equal(PaymentStatus.Refused, payment.Status);
        Assert.Equal("Insufficient funds", payment.FailureReason);
        Assert.True(payment.Approve("gw-tx-2").IsFailure);
    }
}
