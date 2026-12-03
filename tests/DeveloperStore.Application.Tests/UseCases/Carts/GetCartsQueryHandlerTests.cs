using Bogus;
using DeveloperStore.Application.Usecases.Carts;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using NSubstitute;

namespace DeveloperStore.Application.Tests.UseCases.Carts;

public class GetCartsQueryHandlerTests
{
    private readonly ICartsRepository _cartsRepository = Substitute.For<ICartsRepository>();
    private readonly ICartItemsRepository _cartItemsRepository = Substitute.For<ICartItemsRepository>();
    private readonly GetCartsQueryHandler _handler;

    public GetCartsQueryHandlerTests()
    {
        _handler = new GetCartsQueryHandler(_cartsRepository, _cartItemsRepository);
    }

    private static List<Cart> CartFaker(int count) => Enumerable.Range(0, count).Select(_ => TestEntityFactory.NewCart()).ToList();

    private static List<CartItem> CartItemFaker(int count) => Enumerable.Range(0, count).Select(_ => TestEntityFactory.NewCartItem()).ToList();

    [Fact]
    public async Task GetCartsQueryHandler_ShouldReturnSuccess_WhenCartsAndItemsExist()
    {
        // Arrange
        var carts = CartFaker(5);
        var cartItems = CartItemFaker(10);

        _cartsRepository.GetCartsAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult<IEnumerable<Cart>>(carts));
        _cartItemsRepository.GetCartItemsAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult<IEnumerable<CartItem>>(cartItems));

        var query = new GetCartsQuery { Page = 1, PageSize = 5 };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(5, result.Value.Count());
    }

    [Fact]
    public async Task GetCartsQueryHandler_ShouldReturnFailure_WhenNoCartsExist()
    {
        // Arrange
        _cartsRepository.GetCartsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Cart>>(default!));

        var query = new GetCartsQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(DomainErrors.Cart.CartsTableIsEmpty, result.Error);
    }

    [Fact]
    public async Task GetCartsQueryHandler_ShouldReturnFailure_WhenNoCartItemsExist()
    {
        // Arrange
        var carts = CartFaker(5);
        _cartsRepository.GetCartsAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult<IEnumerable<Cart>>(carts));
        _cartItemsRepository.GetCartItemsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<CartItem>>(default!));

        var query = new GetCartsQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(DomainErrors.CartItem.CartItemsTableIsEmpty, result.Error);
    }

    [Fact]
    public async Task GetCartsQueryHandler_ShouldApplyPagination_WhenPageAndPageSizeAreProvided()
    {
        // Arrange
        var carts = CartFaker(10);
        _cartsRepository.GetCartsAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult<IEnumerable<Cart>>(carts));
        _cartItemsRepository.GetCartItemsAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult<IEnumerable<CartItem>>(CartItemFaker(20)));

        var query = new GetCartsQuery { Page = 1, PageSize = 5 };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(5, result.Value.Count());
    }

    [Fact]
    public async Task GetCartsQueryHandler_ShouldReturnFailure_WhenPageIsInvalid()
    {
        // Arrange
        var carts = CartFaker(10);
        _cartsRepository.GetCartsAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult<IEnumerable<Cart>>(carts));
        _cartItemsRepository.GetCartItemsAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult<IEnumerable<CartItem>>(CartItemFaker(20)));

        var query = new GetCartsQuery { Page = -1, PageSize = 5 };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(DomainErrors.Pagination.InvalidPage, result.Error);
    }

    [Fact]
    public async Task GetCartsQueryHandler_ShouldOrderResults_WhenOrderParameterIsProvided()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var carts = new List<Cart>
        {
            TestEntityFactory.NewCart(userId, new DateTime(2023, 1, 3)),
            TestEntityFactory.NewCart(userId, new DateTime(2023, 1, 1)),
            TestEntityFactory.NewCart(userId, new DateTime(2023, 1, 2))
        };

        _cartsRepository.GetCartsAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult<IEnumerable<Cart>>(carts));
        _cartItemsRepository.GetCartItemsAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult<IEnumerable<CartItem>>(CartItemFaker(5)));

        var query = new GetCartsQuery { Order = "id asc" };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var orderedIds = result.Value.Select(c => c.Id).ToList();
        Assert.Equal(carts.OrderBy(cart => cart.Id).Select(cart => cart.Id), orderedIds);
    }
}
