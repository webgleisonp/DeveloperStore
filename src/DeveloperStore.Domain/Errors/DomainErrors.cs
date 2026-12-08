using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Errors;

public static class DomainErrors
{
    public static class Cart
    {
        public static Error CartsTableIsEmpty => new("404", "Carts table is empty");

        public static Error CartNotFound => new("404", "Cart not found");

        public static Error CartExists => new("400", "There is already an active cart for this user");

        public static Error CreateDateRequired => new("400", "CreateDate is required.");

        public static Error ItemsRequired => new("400", "CartItems must contain at least one item.");

        public static Error CartClosed => new("400", "Cart is closed.");

    }

    public static class CartItem
    {
        public static Error CartItemsTableIsEmpty => new("404", "Cart Items table is empty");

        public static Error CartItemNotFound => new("404", "Cart item not found");

        public static Error CartItemExists => new("400", "Cart item is already included");

        public static Error QuantityInvalid => new("400", "Quantity must be between 1 and 20.");

        public static Error PriceInvalid => new("400", "ItemPrice must be greater than zero.");

    }

    public static class Product
    {
        public static Error ProductsTableIsEmpty => new("404", "Products table is empty");

        public static Error ProductNotFound => new("404", "Product not found");

        public static Error ProductExists => new("400", "Product exists");

        public static Error TitleRequired => new("400", "Title is required.");

        public static Error PriceInvalid => new("400", "Price must be greater than zero.");

        public static Error DescriptionRequired => new("400", "Description is required.");

        public static Error CategoryRequired => new("400", "Category is required.");

        public static Error ImageRequired => new("400", "Image is required.");

    }

    public static class Address
    {
        public static Error AddressNotFound => new("404", "Address not found");
        public static Error AddressExists => new("400", "Address exists");
        public static Error CityRequired => new("400", "City is required.");
        public static Error StreetRequired => new("400", "Street is required.");
        public static Error NumberRequired => new("400", "Number is required.");
        public static Error PostCodeRequired => new("400", "PostCode is required.");
    }

    public static class Name
    {
        public static Error FirstNameRequired => new("400", "FirstName is required.");
        public static Error LastNameRequired => new("400", "LastName is required.");
        public static Error NamesMustDiffer => new("400", "FirstName and LastName must be different.");
    }
}
