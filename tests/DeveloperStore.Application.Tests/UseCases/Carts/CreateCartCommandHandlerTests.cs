using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Application.Usecases.Carts;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using NSubstitute;

namespace DeveloperStore.Application.Tests.UseCases.Carts;

public sealed class CreateCartCommandHandlerTests
{
    private readonly ICartRepository _repository = Substitute.For<ICartRepository>();
    private readonly IProductRepository _products = Substitute.For<IProductRepository>();
    private readonly IUnityOfWork _unitOfWork = Substitute.For<IUnityOfWork>();
    private readonly CreateCartCommandHandler _handler;

    public CreateCartCommandHandlerTests() => _handler = new(_repository, _products, _unitOfWork);

    [Fact]
    public async Task Creates_cart_and_items_when_references_exist()
    {
        var userId = Guid.NewGuid();
        var product = TestEntityFactory.NewProduct();
        var requestItems = new[] { new CartItemsRequest { ProductId = product.Id, Quantity = 2, ItemPrice = 50m } };
        _repository.GetCartByCustomerIdAsync(userId, Arg.Any<CancellationToken>()).Returns((Cart)null!);
        _products.GetProductByIdAsync(product.Id, Arg.Any<CancellationToken>()).Returns(product);

        var result = await _handler.Handle(new(userId, DateTime.UtcNow, requestItems), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(userId, result.Value.CustomerId);
        Assert.Single(result.Value.CartItems);
        await _repository.Received(1).CreateCartAsync(Arg.Any<Cart>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Returns_failure_when_active_cart_exists()
    {
        var userId = Guid.NewGuid();
        _repository.GetCartByCustomerIdAsync(userId, Arg.Any<CancellationToken>()).Returns(TestEntityFactory.NewCart(userId));

        var result = await _handler.Handle(new(userId, DateTime.UtcNow, []), CancellationToken.None);

        Assert.Equal(DomainErrors.Cart.CartExists, result.Error);
    }

}
