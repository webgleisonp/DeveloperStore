using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed record GetCartByIdQuery(Guid Id);