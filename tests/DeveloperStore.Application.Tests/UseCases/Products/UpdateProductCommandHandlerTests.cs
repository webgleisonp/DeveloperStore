using Bogus;
using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Application.Usecases.Products;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.ValueObjects;
using NSubstitute;

namespace DeveloperStore.Application.Tests.UseCases.Products;

public class UpdateProductCommandHandlerTests
{
    private readonly IProductRepository _productRepository;
    private readonly IUnityOfWork _unityOfWork;
    private readonly UpdateProductCommandHandler _handler;
    private readonly Faker _faker;

    public UpdateProductCommandHandlerTests()
    {
        _productRepository = Substitute.For<IProductRepository>();
        _unityOfWork = Substitute.For<IUnityOfWork>();
        _handler = new UpdateProductCommandHandler(_productRepository, _unityOfWork);

        _faker = new Faker();
    }

    [Fact]
    public async Task UpdateProductCommandHandler_ShouldReturnSuccess_WhenProductIsFoundAndUpdated()
    {
        // Arrange
        var product = TestEntityFactory.NewProduct();
        var command = new UpdateProductCommand(
            product.Id,
            "Updated Product",
            150.00m,
            "Updated Description",
            "Updated Category",
            "updated-image-url",
            4.5m, 100
        );

        _productRepository.GetProductByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(product));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(command.Title, result.Value.Title);
        Assert.Equal(command.Price, result.Value.Price);
        Assert.Equal(command.Description, result.Value.Description);
        Assert.Equal(command.Category, result.Value.Category);
        Assert.Equal(command.Image, result.Value.Image);
        Assert.Equal(command.RatingRate, result.Value.Rating.Rate);
    }

    [Fact]
    public async Task UpdateProductCommandHandler_ShouldReturnFailure_WhenProductIsNotFound()
    {
        // Arrange
        var command = new UpdateProductCommand(Guid.NewGuid(),
            "Updated Product",
            150.00m,
            "Updated Description",
            "Updated Category",
            "updated-image-url",
            4.5m, 100
        );

        _productRepository.GetProductByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Product>(default!));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(DomainErrors.Product.ProductNotFound, result.Error);
    }

    [Fact]
    public async Task UpdateProductCommandHandler_ShouldUpdateProductFieldsCorrectly()
    {
        // Arrange
        var product = TestEntityFactory.NewProduct();
        var command = new UpdateProductCommand(
            product.Id,
            "Updated Product",
            150.00m,
            "Updated Description",
            "Updated Category",
            "updated-image-url",
            4.5m, 100
        );

        _productRepository.GetProductByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(product));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(command.Title, product.Title);
        Assert.Equal(command.Price, product.Price);
        Assert.Equal(command.Description, product.Description);
        Assert.Equal(command.Category, product.Category);
        Assert.Equal(command.Image, product.Image);
        Assert.Equal(command.RatingRate, product.Rating.Rate);
    }

    [Fact]
    public async Task UpdateProductCommandHandler_ShouldReturnFailure_WhenRepositoryFails()
    {
        // Arrange
        var product = TestEntityFactory.NewProduct();
        var command = new UpdateProductCommand(
            product.Id,
            "Updated Product",
            150.00m,
            "Updated Description",
            "Updated Category",
            "updated-image-url",
            4.5m, 100
        );

        _productRepository.GetProductByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<Product>(new Exception("Database error")));

        // Act e Assert
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command, CancellationToken.None));
    }
}