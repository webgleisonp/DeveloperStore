using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Products;

public sealed record GetProductsQuery(int? Page = null, int? PageSize = null, string? Order = null);
