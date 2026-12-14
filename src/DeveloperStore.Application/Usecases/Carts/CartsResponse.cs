namespace DeveloperStore.Application.Usecases.Carts;

public sealed record CartsResponse(Guid Id, Guid CustomerId, DateTime CreateDate, IEnumerable<CartItemsResponse> CartItems);