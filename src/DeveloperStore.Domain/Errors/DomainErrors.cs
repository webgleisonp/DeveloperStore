using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Errors;

public static class DomainErrors
{
    public static class Cart
    {
        public static Error IdRequired => new("400", "Cart Id is required.");

        public static Error CartsTableIsEmpty => new("404", "Carts table is empty");

        public static Error CartNotFound => new("404", "Cart not found");

        public static Error CartExists => new("400", "There is already an active cart for this user");

        public static Error CreateDateRequired => new("400", "CreateDate is required.");

        public static Error ItemsRequired => new("400", "CartItems must contain at least one item.");

        public static Error CartClosed => new("400", "Cart is closed.");

    }

    public static class CartItem
    {
        public static Error IdRequired => new("400", "CartItem Id is required.");

        public static Error CartItemsTableIsEmpty => new("404", "Cart Items table is empty");

        public static Error CartItemNotFound => new("404", "Cart item not found");

        public static Error CartItemExists => new("400", "Cart item is already included");

        public static Error QuantityInvalid => new("400", "Quantity must be between 1 and 20.");

        public static Error PriceInvalid => new("400", "ItemPrice must be greater than zero.");

        public static Error ProductIdRequired => new("400", "ProductId is required.");

    }

    public static class Product
    {
        public static Error IdRequired => new("400", "Product Id is required.");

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

    public static class Customer
    {
        public static Error CustomerNotFound => new("404", "Customer not found.");
        public static Error CustomerAlreadyExists => new("409", "Customer already exists for this Keycloak user.");
        public static Error KeycloakUserIdRequired => new("400", "KeycloakUserId is required.");
        public static Error NameRequired => new("400", "Name is required.");
        public static Error EmailRequired => new("400", "Email is required.");
        public static Error EmailInvalid => new("400", "Email format is invalid.");
        public static Error AddressRequired => new("400", "Address is required.");
        public static Error AddressNotFound => new("404", "Customer address not found.");
        public static Error CannotRemovePrincipalAddress => new("422", "Cannot remove the only principal active address.");
        public static Error ContactRequired => new("400", "Contact is required.");
        public static Error ContactNotFound => new("404", "Customer contact not found.");
        public static Error CannotRemovePrincipalContact => new("422", "Cannot remove the only principal active contact.");
        public static Error HasActiveOrders => new("409", "Customer cannot be deleted while active orders exist.");
    }

    public static class CustomerAddress
    {
        public static Error AddressRequired => new("400", "Address is required.");
    }

    public static class CustomerContact
    {
        public static Error EmailRequired => new("400", "Email is required.");
        public static Error EmailInvalid => new("400", "Email format is invalid.");
        public static Error PhoneRequired => new("400", "Phone is required.");
    }

    public static class Order
    {
        public static Error OrderNotFound => new("404", "Order not found.");
        public static Error CustomerIdRequired => new("400", "CustomerId is required.");
        public static Error CartIdRequired => new("400", "CartId is required.");
        public static Error ShippingAddressRequired => new("400", "ShippingAddress is required.");
        public static Error ItemsRequired => new("400", "Order must contain at least one item.");
        public static Error InvalidStatusTransition => new("422", "Order status transition is not allowed.");
        public static Error CannotCancelOrder => new("422", "Order cannot be canceled in its current status.");
    }

    public static class OrderItem
    {
        public static Error ProductIdRequired => new("400", "ProductId is required.");
        public static Error QuantityInvalid => new("400", "Quantity must be greater than zero.");
        public static Error UnitPriceInvalid => new("400", "UnitPrice must be greater than zero.");
    }

    public static class Payment
    {
        public static Error PaymentNotFound => new("404", "Payment not found.");
        public static Error OrderIdRequired => new("400", "OrderId is required.");
        public static Error IdempotencyKeyRequired => new("400", "IdempotencyKey is required.");
        public static Error MethodInvalid => new("400", "Payment method is invalid.");
        public static Error AmountInvalid => new("400", "Amount must be greater than zero.");
        public static Error GatewayTransactionIdRequired => new("400", "GatewayTransactionId is required.");
        public static Error FailureReasonRequired => new("400", "FailureReason is required.");
        public static Error InvalidStatusTransition => new("422", "Payment status transition is not allowed.");
    }

    public static class Shipping
    {
        public static Error ShippingNotFound => new("404", "Shipping not found.");
        public static Error OrderIdRequired => new("400", "OrderId is required.");
        public static Error CarrierRequired => new("400", "Carrier is required.");
        public static Error TrackingCodeRequired => new("400", "TrackingCode is required.");
        public static Error ShippedAtRequired => new("400", "ShippedAt is required.");
        public static Error DeliveredAtRequired => new("400", "DeliveredAt is required.");
        public static Error InvalidStatusTransition => new("422", "Shipping status transition is not allowed.");
    }
}
