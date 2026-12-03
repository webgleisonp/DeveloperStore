using DeveloperStore.Application.Abstractions;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Products;

public sealed record UpdateProductCommand(Guid Id, string Title, decimal Price, string Description, string Category, string Image, decimal? RatingRate, int? RatingCount) : IValidatableRequest
{
    public Result IsValid() => Id == Guid.Empty ? Result.Failure(DomainErrors.Request.IdRequired) : Result.Success();
}
