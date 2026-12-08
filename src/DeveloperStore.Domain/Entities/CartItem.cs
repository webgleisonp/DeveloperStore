using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Entities;

public sealed class CartItem : Entity
{
    private CartItem() { }
    private CartItem(Guid id) : base(id) { }

    public Guid CartId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public decimal Price { get; private set; }
    public Cart Cart { get; private set; } = null!;
    public Product Product { get; private set; } = null!;

    public static Result<CartItem> Create(Guid cartId, Guid productId, int quantity, decimal itemPrice)
    {
        var result = ValidateQuantity(quantity);
        if (result.IsFailure) return Result.Failure<CartItem>(result.Error);
        result = ValidatePrice(itemPrice);
        if (result.IsFailure) return Result.Failure<CartItem>(result.Error);
        return Result.Success(new CartItem(Guid.NewGuid()) { CartId = cartId, ProductId = productId, Quantity = quantity, Price = CalculateDiscount(itemPrice, quantity) });
    }

    public static Result<CartItem> Create(Cart cart, Guid productId, int quantity, decimal itemPrice)
    {
        var result = Create(cart.Id, productId, quantity, itemPrice);
        if (result.IsSuccess)
        {
            var attachResult = cart.AddItem(result.Value);
            if (attachResult.IsFailure) return Result.Failure<CartItem>(attachResult.Error);
        }
        return result;
    }

    public Result SetQuantity(int value)
    {
        var result = ValidateQuantity(value);
        if (result.IsFailure) return result;
        Quantity = value;
        return Result.Success();
    }

    public Result SetItemPrice(decimal value)
    {
        var result = ValidatePrice(value);
        if (result.IsFailure) return result;
        Price = CalculateDiscount(value, Quantity);
        return Result.Success();
    }

    internal void AttachTo(Cart cart)
    {
        Cart = cart;
        CartId = cart.Id;
    }

    public static Result ValidateQuantity(int value) =>
        value < 1 || value > 20 ? Result.Failure(DomainErrors.CartItem.QuantityInvalid) : Result.Success();

    public static Result ValidatePrice(decimal value) =>
        value <= 0 ? Result.Failure(DomainErrors.CartItem.PriceInvalid) : Result.Success();

    private static decimal CalculateDiscount(decimal itemPrice, int quantity)
    {
        if (quantity >= 10 && quantity <= 20) return itemPrice * 0.8m;
        if (quantity > 4) return itemPrice * 0.9m;
        return itemPrice;
    }
}
