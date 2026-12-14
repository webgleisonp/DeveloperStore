using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Application.Usecases.Carts;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using NSubstitute;

namespace DeveloperStore.Application.Tests.UseCases.Carts;

public sealed class DeleteCartCommandHandlerTests
{
    private readonly ICartRepository _carts = Substitute.For<ICartRepository>();
    private readonly IUnityOfWork _unitOfWork = Substitute.For<IUnityOfWork>();
    private readonly DeleteCartCommandHandler _handler;

    public DeleteCartCommandHandlerTests() => _handler = new(_carts, _unitOfWork);

    [Fact]
    public async Task Deletes_existing_cart()
    {
        var cart = TestEntityFactory.NewCart();
        _carts.GetCartByIdAsync(cart.Id, Arg.Any<CancellationToken>()).Returns(cart);
        var result = await _handler.Handle(new(cart.Id), CancellationToken.None);
        Assert.True(result.IsSuccess);
        await _carts.Received(1).DeleteCartAsync(cart, Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Returns_failure_when_cart_is_missing()
    {
        var id = Guid.NewGuid();
        _carts.GetCartByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Cart)null!);
        var result = await _handler.Handle(new(id), CancellationToken.None);
        Assert.Equal(DomainErrors.Cart.CartNotFound, result.Error);
    }
}
