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
}
