using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Entities;

public sealed class Cart : AggregateRoot
{
    private readonly List<CartItem> _cartItems = [];

    private Cart() { }

    private Cart(Guid id) : base(id) { }

    public Guid CustomerId { get; private set; }
    public DateTime CreateDate { get; private set; }
    public CartStatus Status { get; private set; }
    public IReadOnlyCollection<CartItem> CartItems => _cartItems.AsReadOnly();

    public static Result<Cart> Create(Guid customerId, DateTime createDate)
    {
        var dateResult = ValidateCreateDate(createDate);
        if (dateResult.IsFailure) return Result.Failure<Cart>(dateResult.Error);
        return Result.Success(new Cart(Guid.NewGuid())
        {
            CustomerId = customerId,
            CreateDate = createDate,
            Status = CartStatus.Active
        });
    }

    public Result AddItem(CartItem? item)
    {
        if (Status == CartStatus.Closed)
            return Result.Failure(DomainErrors.Cart.CartClosed);

        if (item is null) return Result.Failure(DomainErrors.Cart.ItemsRequired);

        if (item.ProductId == Guid.Empty)
            return Result.Failure(DomainErrors.CartItem.ProductIdRequired);

        if (_cartItems.Any(cartItem => cartItem.ProductId == item.ProductId))
            return Result.Failure(DomainErrors.CartItem.CartItemExists);

        item.AttachTo(this);
        _cartItems.Add(item);
        return Result.Success();
    }

    public Result RemoveItem(CartItem? item)
    {
        if (Status == CartStatus.Closed)
            return Result.Failure(DomainErrors.Cart.CartClosed);

        if (item is null)
            return Result.Failure(DomainErrors.Cart.ItemsRequired);

        _cartItems.Remove(item);
        
        return Result.Success();
    }

    public Result Close()
    {
        if (Status == CartStatus.Closed)
            return Result.Success();

        Status = CartStatus.Closed;
        return Result.Success();
    }

    public static Result ValidateCreateDate(DateTime value) =>
        value == default ? Result.Failure(DomainErrors.Cart.CreateDateRequired) : Result.Success();
}
