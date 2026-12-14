using DeveloperStore.Application.Shared.Abstractions;

namespace DeveloperStore.Application.Usecases.Products;

public sealed record GetProductsQuery(int Page = 1, int PageSize = 10, string Order = "") : IDefaultPaginatedRequestQuery;
