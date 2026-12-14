using Bogus;
using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Application.Usecases.Products;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.ValueObjects;
using NSubstitute;

namespace DeveloperStore.Application.Tests.UseCases.Products;

public class DeleteProductCommandHandlerTests
{
    private readonly IProductRepository _productRepository;
    private readonly IUnityOfWork _unitOfWork;
    private readonly DeleteProductCommandHandler _handler;
    private readonly Faker _faker;

    public DeleteProductCommandHandlerTests()
    {
        _productRepository = Substitute.For<IProductRepository>();
        _unitOfWork = Substitute.For<IUnityOfWork>();
        _handler = new DeleteProductCommandHandler(_productRepository, _unitOfWork);

        _faker = new Faker();
    }

    [Fact]
    public async Task DeleteProductCommandHandler_ShouldDeleteProduct_WhenProductExists()
    {
        // Arrange
        var existingProduct = TestEntityFactory.NewProduct();
        var command = new DeleteProductCommand(existingProduct.Id);

        _productRepository.GetProductByIdAsync(command.Id, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(existingProduct));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);

        await _productRepository.Received(1).DeleteProductAsync(existingProduct, Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteProductCommandHandler_ShouldReturnFailure_WhenProductDoesNotExist()
    {
        // Arrange
        var command = new DeleteProductCommand(Guid.NewGuid());

        _productRepository.GetProductByIdAsync(command.Id, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Product>(default!));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(DomainErrors.Product.ProductNotFound, result.Error);

        await _productRepository.DidNotReceive().DeleteProductAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteProductCommandHandler_ShouldThrowException_WhenRepositoryFails()
    {
        // Arrange
        var existingProduct = TestEntityFactory.NewProduct();
        var command = new DeleteProductCommand(existingProduct.Id);

        _productRepository.GetProductByIdAsync(command.Id, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(existingProduct));

        _productRepository.DeleteProductAsync(existingProduct, Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new Exception("Database error")));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command, CancellationToken.None));
    }
}
