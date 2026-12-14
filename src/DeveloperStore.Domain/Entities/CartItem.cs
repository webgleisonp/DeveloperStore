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

    public static Result<CartItem> Create(Product? product, int quantity)
    {
        if (product is null)
            return Result.Failure<CartItem>(DomainErrors.Product.ProductNotFound);

        if (product.Id == Guid.Empty)
            return Result.Failure<CartItem>(DomainErrors.CartItem.ProductIdRequired);

        var result = ValidateQuantity(quantity);
        if (result.IsFailure) 
            return Result.Failure<CartItem>(result.Error);

        result = ValidatePrice(product.Price);
        if (result.IsFailure)
            return Result.Failure<CartItem>(result.Error);

        return Result.Success(new CartItem(Guid.NewGuid())
        {
            ProductId = product.Id,
            Product = product,
            Quantity = quantity,
            Price = CalculateDiscount(product.Price, quantity)
        });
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
