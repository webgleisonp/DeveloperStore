using DeveloperStore.Application.Abstractions;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed class DeleteCartItemCommandHandler(ICartsRepository cartsRepository, ICartItemsRepository cartItemsRepository, IUnityOfWork unityOfWork)
{
    public async Task<Result> Handle(DeleteCartItemCommand request, CancellationToken cancellationToken)
    {
        if (await cartsRepository.GetCartByIdAsync(request.CartId, cancellationToken) is null)
            return Result.Failure(DomainErrors.Cart.CartNotFound);
        var cartItem = await cartItemsRepository.GetItemByIdAsync(request.CartItemId, cancellationToken);
        if (cartItem is null) return Result.Failure(DomainErrors.CartItem.CartItemNotFound);
        await cartItemsRepository.DeleteCartItemAsync(cartItem, cancellationToken);
        await unityOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}