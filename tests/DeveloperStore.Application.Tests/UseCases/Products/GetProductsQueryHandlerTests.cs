using DeveloperStore.Application.Shared;
using DeveloperStore.Application.Usecases.Products;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;

namespace DeveloperStore.Application.Tests.UseCases.Products;

public class GetProductsQueryHandlerTests
{
    [Fact]
    public async Task Returns_products_and_pagination_metadata()
    {
        var products = Enumerable.Range(1, 5)
            .Select(index => TestEntityFactory.NewProduct($"Product {index}", index * 10m))
            .ToArray();
        await using var context = TestEntityFactory.NewApplicationDbContext(products);
        var handler = new GetProductsQueryHandler(context);

        var result = await handler.Handle(new GetProductsQuery(1, 5), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(5, result.Value.Count());
        Assert.Equal(5, result.TotalRecords);
    }

    [Fact]
    public async Task Orders_products_by_price()
    {
        var products = new[]
        {
            TestEntityFactory.NewProduct("Expensive", 100m),
            TestEntityFactory.NewProduct("Cheap", 10m)
        };
        await using var context = TestEntityFactory.NewApplicationDbContext(products);
        var handler = new GetProductsQueryHandler(context);

        var ascending = await handler.Handle(new GetProductsQuery(1, 10, "price asc"), CancellationToken.None);
        var descending = await handler.Handle(new GetProductsQuery(1, 10, "price desc"), CancellationToken.None);

        Assert.Equal("Cheap", ascending.Value.First().Title);
        Assert.Equal("Expensive", descending.Value.First().Title);
    }

    [Fact]
    public async Task Rejects_invalid_pagination()
    {
        await using var context = TestEntityFactory.NewApplicationDbContext();
        var handler = new GetProductsQueryHandler(context);

        Assert.Equal(
            ApplicationErrors.Pagination.InvalidPageSize,
            (await handler.Handle(new GetProductsQuery(1, 0), CancellationToken.None)).Error);
    }

    [Fact]
    public async Task Returns_empty_table_error()
    {
        await using var context = TestEntityFactory.NewApplicationDbContext();
        var handler = new GetProductsQueryHandler(context);

        var result = await handler.Handle(new GetProductsQuery(), CancellationToken.None);

        Assert.Equal(DomainErrors.Product.ProductsTableIsEmpty, result.Error);
    }
}
