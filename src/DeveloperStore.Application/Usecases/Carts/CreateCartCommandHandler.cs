using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed class CreateCartCommandHandler(ICartRepository cartsRepository, IProductRepository productRepository, IUnityOfWork unityOfWork)
{
    public async Task<Result<CartsResponse>> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        var existingCart = await cartsRepository.GetCartByCustomerIdAsync(request.CustomerId, cancellationToken);

        if (existingCart is not null)
            return Result.Failure<CartsResponse>(DomainErrors.Cart.CartExists);

        var cartResult = Cart.Create(request.CustomerId, request.CreateDate);
        if (cartResult.IsFailure)
            return Result.Failure<CartsResponse>(cartResult.Error);

        var cart = cartResult.Value;

        if (request.CartItems is null)
            return Result.Failure<CartsResponse>(DomainErrors.Cart.ItemsRequired);

        foreach (var itemRequest in request.CartItems)
        {
            var product = await productRepository.GetProductByIdAsync(itemRequest.ProductId, cancellationToken);
            if (product is null)
                return Result.Failure<CartsResponse>(DomainErrors.Product.ProductNotFound);

            var item = CartItem.Create(product, itemRequest.Quantity);
            if (item.IsFailure)
                return Result.Failure<CartsResponse>(item.Error);

            var addResult = cart.AddItem(item.Value);
            if (addResult.IsFailure)
                return Result.Failure<CartsResponse>(addResult.Error);
        }

        if (cart.CartItems.Count == 0)
            return Result.Failure<CartsResponse>(DomainErrors.Cart.ItemsRequired);

        await cartsRepository.CreateCartAsync(cart, cancellationToken);

        await unityOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success<CartsResponse>(new(cart.Id, cart.CustomerId, cart.CreateDate, cart.CartItems.Select(ci => new CartItemsResponse(ci.CartId, ci.ProductId, ci.Quantity, ci.Price))));
    }
}
