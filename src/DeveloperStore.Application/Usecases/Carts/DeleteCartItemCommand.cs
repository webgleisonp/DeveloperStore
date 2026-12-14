using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed record DeleteCartItemCommand(Guid CartId, Guid CartItemId)
{
    public Result IsValid()
    {
        if (CartId == Guid.Empty)
            return Result.Failure(DomainErrors.Cart.IdRequired);

        if (CartItemId == Guid.Empty)
            return Result.Failure(DomainErrors.CartItem.IdRequired);

        return Result.Success();
    }
}