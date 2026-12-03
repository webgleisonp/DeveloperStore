using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Products;

public sealed record GetProductsByCategoryQuery(string Category, int? Page = null, int? PageSize = null);
