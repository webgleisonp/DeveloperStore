using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed class GetCartByIdQueryHandler(ICartRepository cartsRepository)
{
    public async Task<Result<CartsResponse>> Handle(GetCartByIdQuery request, CancellationToken cancellationToken)
    {
        var cartExists = await cartsRepository.GetCartByIdAsync(request.Id, cancellationToken);

        if (cartExists is null)
            return Result.Failure<CartsResponse>(DomainErrors.Cart.CartNotFound);

        var itemsResult = cartExists.CartItems.Select(ci => new CartItemsResponse(ci.CartId, ci.ProductId, ci.Quantity, ci.Price));

        return Result.Success(new CartsResponse(cartExists.Id, cartExists.CustomerId, cartExists.CreateDate, itemsResult));
    }
}
