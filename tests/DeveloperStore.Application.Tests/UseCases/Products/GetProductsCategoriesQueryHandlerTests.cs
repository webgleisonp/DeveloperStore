using Bogus;
using DeveloperStore.Application.Usecases.Products;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.ValueObjects;
using NSubstitute;

namespace DeveloperStore.Application.Tests.UseCases.Products;

public class GetProductsCategoriesQueryHandlerTests
{
    private readonly IProductRepository _productRepository;
    private readonly GetProductsCategoriesQueryHandler _handler;
    private readonly Faker _faker;

    public GetProductsCategoriesQueryHandlerTests()
    {
        _productRepository = Substitute.For<IProductRepository>();
        _handler = new GetProductsCategoriesQueryHandler(_productRepository);

        _faker = new Faker();
    }

    [Fact]
    public async Task GetProductsCategoriesQueryHandler_ShouldReturnCategories_WhenProductsExist()
    {
        // Arrange
        var products = Enumerable.Range(0, 5).Select(_ => TestEntityFactory.NewProduct()).ToList();
        var distinctCategories = products.Select(p => p.Category).Distinct();
        var query = new GetProductsCategoriesQuery();

        _productRepository.GetProductsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Product>>(products));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(distinctCategories.Count(), result.Value.Count());

        await _productRepository.Received(1).GetProductsAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetProductsCategoriesQueryHandler_ShouldPaginateCategories()
    {
        var products = Enumerable.Range(0, 25)
            .Select(index => TestEntityFactory.NewProduct(category: $"Category-{index}"))
            .ToList();
        var query = new GetProductsCategoriesQuery(Page: 2, PageSize: 10);

        _productRepository.GetProductsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Product>>(products));

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(25, result.TotalRecords);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(10, result.Value.Count());
    }

    [Fact]
    public async Task GetProductsCategoriesQueryHandler_ShouldRejectInvalidPageSize()
    {
        var products = Enumerable.Range(0, 2).Select(_ => TestEntityFactory.NewProduct()).ToList();
        var query = new GetProductsCategoriesQuery(Page: 1, PageSize: 0);

        _productRepository.GetProductsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Product>>(products));

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(DomainErrors.Pagination.InvalidPageSize, result.Error);
    }

    [Fact]
    public async Task GetProductsCategoriesQueryHandler_ShouldReturnFailure_WhenNoProductsExist()
    {
        // Arrange
        var query = new GetProductsCategoriesQuery();

        _productRepository.GetProductsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Product>>(new List<Product>()));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(DomainErrors.Product.ProductsTableIsEmpty, result.Error);

        await _productRepository.Received(1).GetProductsAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetProductsCategoriesQueryHandler_ShouldReturnFailure_WhenRepositoryReturnsNull()
    {
        // Arrange
        var query = new GetProductsCategoriesQuery();

        _productRepository.GetProductsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Product>>(default!));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(DomainErrors.Product.ProductsTableIsEmpty, result.Error);

        await _productRepository.Received(1).GetProductsAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetProductsCategoriesQueryHandler_ShouldThrowException_WhenRepositoryFails()
    {
        // Arrange
        var query = new GetProductsCategoriesQuery();

        _productRepository.GetProductsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException<IEnumerable<Product>>(new Exception("Database error")));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(query, CancellationToken.None));
    }
}
