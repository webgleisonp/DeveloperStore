using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed record CreateCartCommand(Guid CustomerId, DateTime CreateDate, IEnumerable<CartItemsRequest>? CartItems)
{
    public Result IsValid()
    {
        var dateResult = Cart.ValidateCreateDate(CreateDate);
        if (dateResult.IsFailure) return dateResult;
        if (CartItems is null || !CartItems.Any()) return Result.Failure(DomainErrors.Cart.ItemsRequired);
        foreach (var item in CartItems)
        {
            if (item is null) return Result.Failure(DomainErrors.Cart.ItemsRequired);
            if (item.ProductId == Guid.Empty)
                return Result.Failure(DomainErrors.CartItem.ProductIdRequired);

            var quantityResult = CartItem.ValidateQuantity(item.Quantity);
            if (quantityResult.IsFailure) return Result.Failure(quantityResult.Error);
        }
        return Result.Success();
    }
}
