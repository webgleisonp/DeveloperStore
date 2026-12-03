using DeveloperStore.Application.Abstractions;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed record DeleteCartItemCommand(Guid CartId, Guid CartItemId) : IValidatableRequest
{
    public Result IsValid()
    {
        if (CartId == Guid.Empty) return Result.Failure(DomainErrors.Request.IdRequired);
        return CartItemId == Guid.Empty ? Result.Failure(DomainErrors.Request.IdRequired) : Result.Success();
    }
}