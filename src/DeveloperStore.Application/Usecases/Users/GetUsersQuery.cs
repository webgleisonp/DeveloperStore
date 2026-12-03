using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Users;
public sealed record GetUsersQuery(int? Page = null, int? PageSize = null, string? Order = null);
