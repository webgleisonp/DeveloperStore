using DeveloperStore.Application.Abstractions;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed record AddItemToCartCommand(Guid CartId, Guid ProductId, int Quantity, decimal ItemPrice) : IValidatableRequest
{
    public Result IsValid()
    {
        var result = CartItem.ValidateQuantity(Quantity);
        return result.IsFailure ? result : CartItem.ValidatePrice(ItemPrice);
    }
}