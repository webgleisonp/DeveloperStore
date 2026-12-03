using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Users;

public sealed record GetUserByIdQuery(Guid Id);