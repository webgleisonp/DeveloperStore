using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Domain.Entities;

public sealed class Order : AggregateRoot
{
    private readonly List<OrderItem> _orderItems = [];

    private Order() { }

    private Order(Guid id) : base(id) { }

    public Guid CustomerId { get; private set; }
    public Guid CartId { get; private set; }
    public Address ShippingAddress { get; private set; } = null!;
    public decimal TotalAmount { get; private set; }
    public OrderStatus Status { get; private set; }
    public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

    public static Result<Order> Create(
        Guid customerId,
        Guid cartId,
        Address? shippingAddress,
        IEnumerable<OrderItem>? items)
    {
        if (customerId == Guid.Empty)
            return Result.Failure<Order>(DomainErrors.Order.CustomerIdRequired);

        if (cartId == Guid.Empty)
            return Result.Failure<Order>(DomainErrors.Order.CartIdRequired);

        if (shippingAddress is null)
            return Result.Failure<Order>(DomainErrors.Order.ShippingAddressRequired);

        var itemList = items?.Where(i => i is not null).ToList() ?? [];
        if (itemList.Count == 0)
            return Result.Failure<Order>(DomainErrors.Order.ItemsRequired);

        var order = new Order(Guid.NewGuid())
        {
            CustomerId = customerId,
            CartId = cartId,
            ShippingAddress = shippingAddress,
            Status = OrderStatus.Open
        };

        foreach (var item in itemList)
        {
            item.AttachTo(order);
            order._orderItems.Add(item);
        }

        order.TotalAmount = order._orderItems.Sum(i => i.TotalPrice);

        return Result.Success(order);
    }

    public Result StartPaymentProcessing()
    {
        if (Status is not (OrderStatus.Open or OrderStatus.AwaitingPayment))
            return Result.Failure(DomainErrors.Order.InvalidStatusTransition);

        Status = OrderStatus.PaymentProcessing;
        return Result.Success();
    }

    public Result MarkAwaitingPayment()
    {
        if (Status != OrderStatus.PaymentProcessing)
            return Result.Failure(DomainErrors.Order.InvalidStatusTransition);

        Status = OrderStatus.AwaitingPayment;
        return Result.Success();
    }

    public Result RevertToOpenFromPaymentFailure()
    {
        if (Status != OrderStatus.PaymentProcessing)
            return Result.Failure(DomainErrors.Order.InvalidStatusTransition);

        Status = OrderStatus.Open;
        return Result.Success();
    }

    public Result MarkAsPaid()
    {
        if (Status is not (OrderStatus.PaymentProcessing or OrderStatus.AwaitingPayment))
            return Result.Failure(DomainErrors.Order.InvalidStatusTransition);

        Status = OrderStatus.Paid;
        return Result.Success();
    }

    public Result StartShipping()
    {
        if (Status != OrderStatus.Paid)
            return Result.Failure(DomainErrors.Order.InvalidStatusTransition);

        Status = OrderStatus.Shipping;
        return Result.Success();
    }

    public Result Complete()
    {
        if (Status != OrderStatus.Shipping)
            return Result.Failure(DomainErrors.Order.InvalidStatusTransition);

        Status = OrderStatus.Completed;
        return Result.Success();
    }

    public Result Cancel()
    {
        if (Status is not (OrderStatus.Open or OrderStatus.AwaitingPayment))
            return Result.Failure(DomainErrors.Order.CannotCancelOrder);

        Status = OrderStatus.Canceled;
        return Result.Success();
    }
}
