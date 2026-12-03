
using DeveloperStore.Domain.Entities;

namespace DeveloperStore.Domain.Abstractions.Repositories;

public interface ICartItemsRepository
{
    Task CreateCartItemAsync(CartItem cartItem, CancellationToken cancellationToken);
    Task DeleteCartItemAsync(CartItem cartItem, CancellationToken cancellationToken);
    Task<CartItem> GetCartItemByProductIdAsync(Guid cartId, Guid productId, CancellationToken cancellationToken);
    Task<IEnumerable<CartItem>> GetCartItemsAsync(CancellationToken cancellationToken);
    Task<CartItem> GetItemByIdAsync(Guid cartItemId, CancellationToken cancellation);
    Task<IEnumerable<CartItem>> GetItemsByCartIdAsync(Guid id, CancellationToken cancellationToken);
}
