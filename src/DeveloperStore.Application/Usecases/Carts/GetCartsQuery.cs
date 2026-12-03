using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed record GetCartsQuery(int? Page = null, int? PageSize = null, string? Order = null);