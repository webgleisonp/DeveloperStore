namespace DeveloperStore.Application.Usecases.Carts;

public sealed record AddItemToCartCommand(Guid CartId, Guid ProductId, int Quantity, decimal ItemPrice);