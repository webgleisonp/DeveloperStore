using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed class DeleteCartCommandHandler(ICartRepository cartsRepository, IUnityOfWork unityOfWork)
{
    public async Task<Result> Handle(DeleteCartCommand request, CancellationToken cancellationToken)
    {
        var cartExists = await cartsRepository.GetCartByIdAsync(request.Id, cancellationToken);

        if (cartExists is null)
            return Result.Failure<CartsResponse>(DomainErrors.Cart.CartNotFound);

        await cartsRepository.DeleteCartAsync(cartExists, cancellationToken);

        await unityOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
