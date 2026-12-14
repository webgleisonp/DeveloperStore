namespace DeveloperStore.Application.Usecases.Carts;

public sealed record CartsRequest(Guid CustomerId, DateTime CreateDate, IEnumerable<CartItemsRequest> CartItems);