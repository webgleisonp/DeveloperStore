using DeveloperStore.Application.Abstractions;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed class CreateCartCommandHandler(ICartsRepository cartsRepository, IUserRepository userRepository, IProductRepository productRepository, IUnityOfWork unityOfWork)
{
    public async Task<Result<CartsResponse>> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.GetUserByIdAsync(request.UserId, cancellationToken) is null)
            return Result.Failure<CartsResponse>(DomainErrors.User.UserNotFound);
        if (await cartsRepository.GetCartByUserIdAsync(request.UserId, cancellationToken) is not null)
            return Result.Failure<CartsResponse>(DomainErrors.Cart.CartExists);

        var cartResult = Cart.Create(request.UserId, request.CreateDate);
        if (cartResult.IsFailure) return Result.Failure<CartsResponse>(cartResult.Error);
        var cart = cartResult.Value;
        var items = new List<CartItem>();
        foreach (var itemRequest in request.CartItems!)
        {
            if (await productRepository.GetProductByIdAsync(itemRequest.ProductId, cancellationToken) is null)
                return Result.Failure<CartsResponse>(DomainErrors.Product.ProductNotFound);
            var item = CartItem.Create(cart, itemRequest.ProductId, itemRequest.Quantity, itemRequest.ItemPrice);
            if (item.IsFailure) return Result.Failure<CartsResponse>(item.Error);
            items.Add(item.Value);
        }
        if (items.Count == 0) return Result.Failure<CartsResponse>(CartErrors.ItemsRequired);
        await cartsRepository.CreateCartAsync(cart, cancellationToken);
        await unityOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(ToResponse(cart));
    }

    private static CartsResponse ToResponse(Cart cart) => new(cart.Id, cart.UserId, cart.CreateDate, cart.CartItems.Select(ci => new CartItemsResponse(ci.CartId, ci.ProductId, ci.Quantity, ci.Price)));
}
