using DeveloperStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeveloperStore.Application.Tests.Domain;

public static class TestEntityFactory
{
    public static TestApplicationDbContext NewApplicationDbContext(params Product[] products)
    {
        var options = new DbContextOptionsBuilder<TestApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new TestApplicationDbContext(options);
        if (products.Length > 0)
        {
            context.Products.AddRange(products);
            context.SaveChanges();
        }
        return context;
    }
    public static Cart NewCart(Guid? customerId = null, DateTime? createDate = null) =>
        Cart.Create(customerId ?? Guid.NewGuid(), createDate ?? DateTime.UtcNow).Value;

    public static Product NewProduct(
        string title = "Product",
        decimal price = 10m,
        string description = "Description",
        string category = "Category",
        string image = "image.jpg") =>
        Product.Create(title, price, description, category, image, null).Value;

    public static CartItem NewCartItem(
        Guid cartId = default,
        int quantity = 1,
        decimal price = 10m)
    {
        var product = NewProduct(price: price);
        var item = CartItem.Create(product, quantity).Value;

        if (cartId != Guid.Empty)
        {
            var cart = NewCart();
            cart.AddItem(item);
        }

        return item;
    }
}
