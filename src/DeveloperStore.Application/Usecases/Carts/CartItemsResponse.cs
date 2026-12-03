namespace DeveloperStore.Application.Usecases.Carts;

public sealed record CartItemsResponse(Guid CartId, Guid ProductId, int Quantity, decimal ItemPrice);
