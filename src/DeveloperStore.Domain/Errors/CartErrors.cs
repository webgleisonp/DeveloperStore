using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Errors;

public static class CartErrors
{
    public static Error CreateDateRequired => new("400", "CreateDate is required.");
    public static Error ItemsRequired => new("400", "CartItems must contain at least one item.");
}
