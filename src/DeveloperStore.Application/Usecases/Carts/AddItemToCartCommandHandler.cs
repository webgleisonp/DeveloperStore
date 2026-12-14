using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed class AddItemToCartCommandHandler(ICartRepository cartRepository, IProductRepository productRepository, IUnityOfWork unityOfWork)
{
    public async Task<Result<CartsResponse>> Handle(AddItemToCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.GetCartByIdAsync(request.CartId, cancellationToken);
        
        if (cart is null)
            return Result.Failure<CartsResponse>(DomainErrors.Cart.CartNotFound);

        if (cart.CartItems.Any(ci => ci.ProductId == request.ProductId))
            return Result.Failure<CartsResponse>(DomainErrors.CartItem.CartItemExists);

        var product = await productRepository.GetProductByIdAsync(request.ProductId, cancellationToken);
        if (product is null)
            return Result.Failure<CartsResponse>(DomainErrors.Product.ProductNotFound);

        var itemResult = CartItem.Create(product, request.Quantity);
        if (itemResult.IsFailure)
            return Result.Failure<CartsResponse>(itemResult.Error);

        var addResult = cart.AddItem(itemResult.Value);
        if (addResult.IsFailure)
            return Result.Failure<CartsResponse>(addResult.Error);

        await unityOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new CartsResponse(cart.Id, cart.CustomerId, cart.CreateDate, cart.CartItems.Select(ci => new CartItemsResponse(ci.CartId, ci.ProductId, ci.Quantity, ci.Price))));
    }
}