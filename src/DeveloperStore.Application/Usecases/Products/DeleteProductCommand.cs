using DeveloperStore.Application.Abstractions;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Products;

public sealed record DeleteProductCommand(Guid Id) : IValidatableRequest
{
    public Result IsValid() => Id == Guid.Empty ? Result.Failure(DomainErrors.Request.IdRequired) : Result.Success();
}