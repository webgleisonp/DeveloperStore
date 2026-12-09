using DeveloperStore.Domain.Entities;

namespace DeveloperStore.Domain.Tests.Entities;

public sealed class ProductTests
{
    [Fact]
    public void FactoryAcceptsValidProductAndRejectsInvalidFields()
    {
        var valid = Product.Create("Item", 10m, "Description", "Category", "image.jpg", null);
        Assert.True(valid.IsSuccess);

        Assert.True(Product.Create(" ", 10m, "Description", "Category", "image.jpg", null).IsFailure);
        Assert.True(Product.Create("Item", 0m, "Description", "Category", "image.jpg", null).IsFailure);
        Assert.True(Product.Create("Item", 10m, " ", "Category", "image.jpg", null).IsFailure);
        Assert.True(Product.Create("Item", 10m, "Description", " ", "image.jpg", null).IsFailure);
        Assert.True(Product.Create("Item", 10m, "Description", "Category", " ", null).IsFailure);
    }

    [Fact]
    public void FailedSetterPreservesCurrentValue()
    {
        var product = Product.Create("Item", 10m, "Description", "Category", "image.jpg", null).Value;

        Assert.True(product.SetPrice(0m).IsFailure);
        Assert.Equal(10m, product.Price);

        Assert.True(product.SetTitle(" ").IsFailure);
        Assert.Equal("Item", product.Title);
    }

    [Fact]
    public void CartItemsCollectionIsReadOnlyByType()
    {
        var property = typeof(Product).GetProperty(nameof(Product.CartItems));

        Assert.NotNull(property);
        Assert.True(property!.PropertyType.IsGenericType);
        Assert.Equal(typeof(IReadOnlyCollection<>), property.PropertyType.GetGenericTypeDefinition());
    }
}
