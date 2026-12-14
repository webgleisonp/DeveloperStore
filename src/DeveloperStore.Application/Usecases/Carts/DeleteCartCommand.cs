using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed record DeleteCartCommand(Guid Id)
{
    public Result IsValid() => Id == Guid.Empty ? Result.Failure(DomainErrors.Cart.IdRequired) : Result.Success();
}