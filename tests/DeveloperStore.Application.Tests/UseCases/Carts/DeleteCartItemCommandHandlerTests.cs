using DeveloperStore.Application.Abstractions;
using DeveloperStore.Application.Usecases.Carts;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using NSubstitute;

namespace DeveloperStore.Application.Tests.UseCases.Carts;

public sealed class DeleteCartItemCommandHandlerTests
{
    private readonly ICartsRepository _carts = Substitute.For<ICartsRepository>();
    private readonly ICartItemsRepository _items = Substitute.For<ICartItemsRepository>();
    private readonly IUnityOfWork _unitOfWork = Substitute.For<IUnityOfWork>();
    private readonly DeleteCartItemCommandHandler _handler;

    public DeleteCartItemCommandHandlerTests() => _handler = new(_carts, _items, _unitOfWork);

    [Fact]
    public async Task Deletes_existing_cart_item_after_cart_check()
    {
        var cart = TestEntityFactory.NewCart();
        var item = TestEntityFactory.NewCartItem(cart.Id);
        _carts.GetCartByIdAsync(cart.Id, Arg.Any<CancellationToken>()).Returns(cart);
        _items.GetItemByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        var result = await _handler.Handle(new(cart.Id, item.Id), CancellationToken.None);
        Assert.True(result.IsSuccess);
        await _items.Received(1).DeleteCartItemAsync(item, Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Returns_failure_when_cart_is_missing()
    {
        var result = await _handler.Handle(new(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);
        Assert.Equal(DomainErrors.Cart.CartNotFound, result.Error);
    }

    [Fact]
    public async Task Returns_failure_when_item_is_missing()
    {
        var cart = TestEntityFactory.NewCart();
        _carts.GetCartByIdAsync(cart.Id, Arg.Any<CancellationToken>()).Returns(cart);
        var itemId = Guid.NewGuid();
        _items.GetItemByIdAsync(itemId, Arg.Any<CancellationToken>()).Returns((CartItem)null!);
        var result = await _handler.Handle(new(cart.Id, itemId), CancellationToken.None);
        Assert.Equal(DomainErrors.CartItem.CartItemNotFound, result.Error);
    }
}
