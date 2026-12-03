namespace DeveloperStore.Application.Usecases.Carts;

public sealed record CartItemsRequest(Guid ProductId, int Quantity, decimal ItemPrice);