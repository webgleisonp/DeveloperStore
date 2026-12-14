using DeveloperStore.Application.Shared.Abstractions;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed record GetCartsQuery(int Page = 1, int PageSize = 10, string Order = "") : IDefaultPaginatedRequestQuery;