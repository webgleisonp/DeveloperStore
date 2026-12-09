using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Entities;

public sealed class OrderItem : Entity
{
    private OrderItem() { }

    private OrderItem(Guid id) : base(id) { }

    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TotalPrice => Quantity * UnitPrice;

    public static Result<OrderItem> Create(Guid productId, int quantity, decimal unitPrice)
    {
        if (productId == Guid.Empty)
            return Result.Failure<OrderItem>(DomainErrors.OrderItem.ProductIdRequired);

        if (quantity <= 0)
            return Result.Failure<OrderItem>(DomainErrors.OrderItem.QuantityInvalid);

        if (unitPrice <= 0)
            return Result.Failure<OrderItem>(DomainErrors.OrderItem.UnitPriceInvalid);

        return Result.Success(new OrderItem(Guid.NewGuid())
        {
            ProductId = productId,
            Quantity = quantity,
            UnitPrice = unitPrice
        });
    }

    internal void AttachTo(Order order)
    {
        OrderId = order.Id;
    }
}
