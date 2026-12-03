using DeveloperStore.Application.Abstractions;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed record CreateCartCommand(Guid UserId, DateTime CreateDate, IEnumerable<CartItemsRequest>? CartItems) : IValidatableRequest
{
    public Result IsValid()
    {
        var dateResult = Cart.ValidateCreateDate(CreateDate);
        if (dateResult.IsFailure) return dateResult;
        if (CartItems is null || !CartItems.Any()) return Result.Failure(CartErrors.ItemsRequired);
        foreach (var item in CartItems)
        {
            if (item is null) return Result.Failure(CartErrors.ItemsRequired);
            var itemResult = CartItem.Create(Guid.Empty, item.ProductId, item.Quantity, item.ItemPrice);
            if (itemResult.IsFailure) return Result.Failure(itemResult.Error);
        }
        return Result.Success();
    }
}
