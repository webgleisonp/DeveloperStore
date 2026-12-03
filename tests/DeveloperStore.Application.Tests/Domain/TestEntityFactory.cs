using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Application.Tests.Domain;

internal static class TestEntityFactory
{
    public static Name NewName(string firstName = "Alex", string lastName = "Morgan") => Name.Create(firstName, lastName).Value;

    public static Address NewAddress(string city = "Springfield", string street = "Main Street", int number = 100, string postCode = "12345") =>
        Address.Create(city, street, number, postCode).Value;

    public static Rating NewRating(decimal? rate = 4.5m, int? count = 10) => Rating.Create(rate, count).Value;

    public static User NewUser() => User.Create("alex.morgan@example.test", "alexmorgan", "password1", NewName(), NewAddress(), "555-0100", Status.Active, Role.Client).Value;

    public static Product NewProduct(string title = "Sample product", decimal price = 25m, string description = "A product", string category = "General", string image = "sample.jpg") =>
        Product.Create(title, price, description, category, image, NewRating()).Value;

    public static Cart NewCart(Guid? userId = null, DateTime? createDate = null) => Cart.Create(userId ?? Guid.NewGuid(), createDate ?? DateTime.UtcNow).Value;

    public static CartItem NewCartItem(Guid? cartId = null, Guid? productId = null, int quantity = 2, decimal price = 20m) =>
        CartItem.Create(cartId ?? Guid.NewGuid(), productId ?? Guid.NewGuid(), quantity, price).Value;
}
