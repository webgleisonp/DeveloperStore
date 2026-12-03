using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Products;

public sealed record GetProductsCategoriesQuery(int? Page = null, int? PageSize = null);
