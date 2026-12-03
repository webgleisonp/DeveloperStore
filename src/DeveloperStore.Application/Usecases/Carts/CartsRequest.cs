namespace DeveloperStore.Application.Usecases.Carts;

public sealed record CartsRequest(Guid UserId, DateTime CreateDate, IEnumerable<CartItemsRequest> CartItems);