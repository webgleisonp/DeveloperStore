using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Products;

public sealed record GetProductByIdQuery(Guid Id);
