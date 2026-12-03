namespace DeveloperStore.Application.Usecases.Carts;

public sealed record CartsResponse(Guid Id, Guid UserId, DateTime CreateDate, IEnumerable<CartItemsResponse> CartItems);