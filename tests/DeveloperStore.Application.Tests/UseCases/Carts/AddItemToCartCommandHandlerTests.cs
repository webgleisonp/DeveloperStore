using DeveloperStore.Application.Abstractions;
using DeveloperStore.Application.Usecases.Carts;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using NSubstitute;

namespace DeveloperStore.Application.Tests.UseCases.Carts;

public sealed class AddItemToCartCommandHandlerTests
{
    private readonly ICartsRepository _carts = Substitute.For<ICartsRepository>();
    private readonly ICartItemsRepository _items = Substitute.For<ICartItemsRepository>();
    private readonly IProductRepository _products = Substitute.For<IProductRepository>();
    private readonly IUnityOfWork _unitOfWork = Substitute.For<IUnityOfWork>();
    private readonly AddItemToCartCommandHandler _handler;

    public AddItemToCartCommandHandlerTests() => _handler = new(_carts, _items, _products, _unitOfWork);

    [Fact]
    public async Task Adds_item_to_existing_cart()
    {
        var cart = TestEntityFactory.NewCart();
        var product = TestEntityFactory.NewProduct();
        var command = new AddItemToCartCommand(cart.Id, product.Id, 2, 50m);
        var item = CartItem.Create(cart, product.Id, 2, 50m).Value;
        _carts.GetCartByIdAsync(cart.Id, Arg.Any<CancellationToken>()).Returns(cart);
        _products.GetProductByIdAsync(product.Id, Arg.Any<CancellationToken>()).Returns(product);
        _items.GetCartItemByProductIdAsync(cart.Id, product.Id, Arg.Any<CancellationToken>()).Returns((CartItem)null!);
        _items.GetItemsByCartIdAsync(cart.Id, Arg.Any<CancellationToken>()).Returns([item]);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(cart.Id, result.Value.Id);
        Assert.Single(result.Value.CartItems);
        await _items.Received(1).CreateCartItemAsync(Arg.Any<CartItem>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Returns_failure_when_cart_is_missing()
    {
        var result = await _handler.Handle(new(Guid.NewGuid(), Guid.NewGuid(), 2, 50m), CancellationToken.None);
        Assert.Equal(DomainErrors.Cart.CartNotFound, result.Error);
    }

    [Fact]
    public async Task Returns_failure_when_item_already_exists()
    {
        var cart = TestEntityFactory.NewCart();
        var product = TestEntityFactory.NewProduct();
        var item = CartItem.Create(cart.Id, product.Id, 2, 50m).Value;
        _carts.GetCartByIdAsync(cart.Id, Arg.Any<CancellationToken>()).Returns(cart);
        _products.GetProductByIdAsync(product.Id, Arg.Any<CancellationToken>()).Returns(product);
        _items.GetCartItemByProductIdAsync(cart.Id, product.Id, Arg.Any<CancellationToken>()).Returns(item);

        var result = await _handler.Handle(new(cart.Id, product.Id, 2, 50m), CancellationToken.None);

        Assert.Equal(DomainErrors.CartItem.CartItemExists, result.Error);
    }
}
