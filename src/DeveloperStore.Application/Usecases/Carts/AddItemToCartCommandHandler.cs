using DeveloperStore.Application.Abstractions;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed class AddItemToCartCommandHandler(ICartsRepository cartRepository, ICartItemsRepository cartItemsRepository, IProductRepository productRepository, IUnityOfWork unityOfWork)
{
    public async Task<Result<CartsResponse>> Handle(AddItemToCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.GetCartByIdAsync(request.CartId, cancellationToken);
        if (cart is null) return Result.Failure<CartsResponse>(DomainErrors.Cart.CartNotFound);
        if (await productRepository.GetProductByIdAsync(request.ProductId, cancellationToken) is null)
            return Result.Failure<CartsResponse>(DomainErrors.Product.ProductNotFound);
        if (await cartItemsRepository.GetCartItemByProductIdAsync(request.CartId, request.ProductId, cancellationToken) is not null)
            return Result.Failure<CartsResponse>(DomainErrors.CartItem.CartItemExists);

        var itemResult = CartItem.Create(cart, request.ProductId, request.Quantity, request.ItemPrice);
        if (itemResult.IsFailure) return Result.Failure<CartsResponse>(itemResult.Error);
        await cartItemsRepository.CreateCartItemAsync(itemResult.Value, cancellationToken);
        await unityOfWork.SaveChangesAsync(cancellationToken);

        var cartItems = await cartItemsRepository.GetItemsByCartIdAsync(request.CartId, cancellationToken);
        if (!cartItems.Any()) return Result.Failure<CartsResponse>(DomainErrors.CartItem.CartItemNotFound);
        return Result.Success(new CartsResponse(cart.Id, cart.UserId, cart.CreateDate, cartItems.Select(ci => new CartItemsResponse(ci.CartId, ci.ProductId, ci.Quantity, ci.Price))));
    }
}