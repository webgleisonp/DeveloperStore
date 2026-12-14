using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Products;

public sealed record DeleteProductCommand(Guid Id)
{
    public Result IsValid() => Id == Guid.Empty ? Result.Failure(DomainErrors.Product.IdRequired) : Result.Success();
}