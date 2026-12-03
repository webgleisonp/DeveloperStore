using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Errors;

public static class CartItemErrors
{
    public static Error QuantityInvalid => new("400", "Quantity must be between 1 and 20.");
    public static Error PriceInvalid => new("400", "ItemPrice must be greater than zero.");
}
