using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed class DeleteCartItemCommandHandler(ICartRepository cartsRepository, IUnityOfWork unityOfWork)
{
    public async Task<Result> Handle(DeleteCartItemCommand request, CancellationToken cancellationToken)
    {
        var cart = await cartsRepository.GetCartByIdAsync(request.CartId, cancellationToken);

        if (cart is null)
            return Result.Failure(DomainErrors.Cart.CartNotFound);

        var cartItem = cart.CartItems.SingleOrDefault(ci => ci.Id == request.CartItemId);
        if (cartItem is null)
            return Result.Failure(DomainErrors.CartItem.CartItemNotFound);

        cart.RemoveItem(cartItem);

        await cartsRepository.UpdateCartAsync(cart, cancellationToken);
        
        await unityOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success();
    }
}