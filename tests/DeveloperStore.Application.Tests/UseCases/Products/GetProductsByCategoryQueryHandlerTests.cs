using Bogus;
using DeveloperStore.Application.Usecases.Products;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.ValueObjects;
using NSubstitute;

namespace DeveloperStore.Application.Tests.UseCases.Products;

public class GetProductsByCategoryQueryHandlerTests
{
    private readonly IProductRepository _productRepository;
    private readonly GetProductsByCategoryQueryHandler _handler;
    private readonly Faker _faker;

    public GetProductsByCategoryQueryHandlerTests()
    {
        _productRepository = Substitute.For<IProductRepository>();
        _handler = new GetProductsByCategoryQueryHandler(_productRepository);

        _faker = new Faker();
    }

    [Fact]
    public async Task GetProductsByCategoryQueryHandler_ShouldReturnProducts_WhenCategoryExists()
    {
        // Arrange
        var category = "Electronics";
        var products = Enumerable.Range(0, 3).Select(_ => TestEntityFactory.NewProduct(category: category)).ToList();
        var query = new GetProductsByCategoryQuery(category);

        _productRepository.GetProductsByCategoryAsync(category, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Product>>(products));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(3, result.Value.Count());

        await _productRepository.Received(1).GetProductsByCategoryAsync(category, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetProductsByCategoryQueryHandler_ShouldPaginateProducts()
    {
        var category = "Electronics";
        var products = Enumerable.Range(0, 25)
            .Select(_ => TestEntityFactory.NewProduct(category: category))
            .ToList();
        var query = new GetProductsByCategoryQuery(category, Page: 2, PageSize: 10);

        _productRepository.GetProductsByCategoryAsync(category, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Product>>(products));

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(25, result.TotalRecords);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(10, result.Value.Count());
    }

    [Fact]
    public async Task GetProductsByCategoryQueryHandler_ShouldRejectInvalidPageSize()
    {
        var category = "Electronics";
        var products = Enumerable.Range(0, 2)
            .Select(_ => TestEntityFactory.NewProduct(category: category))
            .ToList();
        var query = new GetProductsByCategoryQuery(category, Page: 1, PageSize: 0);

        _productRepository.GetProductsByCategoryAsync(category, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Product>>(products));

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(DomainErrors.Pagination.InvalidPageSize, result.Error);
    }

    [Fact]
    public async Task GetProductsByCategoryQueryHandler_ShouldReturnFailure_WhenNoProductsFound()
    {
        // Arrange
        var category = "NonExistentCategory";
        var query = new GetProductsByCategoryQuery(category);

        _productRepository.GetProductsByCategoryAsync(category, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Product>>(new List<Product>()));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(DomainErrors.Product.ProductNotFound, result.Error);

        await _productRepository.Received(1).GetProductsByCategoryAsync(category, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetProductsByCategoryQueryHandler_ShouldReturnFailure_WhenRepositoryReturnsNull()
    {
        // Arrange
        var category = "SomeCategory";
        var query = new GetProductsByCategoryQuery(category);

        _productRepository.GetProductsByCategoryAsync(category, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Product>>(default!));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(DomainErrors.Product.ProductNotFound, result.Error);

        await _productRepository.Received(1).GetProductsByCategoryAsync(category, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetProductsByCategoryQueryHandler_ShouldThrowException_WhenRepositoryFails()
    {
        // Arrange
        var category = "SomeCategory";
        var query = new GetProductsByCategoryQuery(category);

        _productRepository.GetProductsByCategoryAsync(category, Arg.Any<CancellationToken>())
            .Returns(Task.FromException<IEnumerable<Product>>(new Exception("Database error")));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(query, CancellationToken.None));
    }
}
