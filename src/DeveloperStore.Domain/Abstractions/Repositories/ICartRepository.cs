using DeveloperStore.Domain.Entities;

namespace DeveloperStore.Domain.Abstractions.Repositories;

public interface ICartRepository
{
    Task CreateCartAsync(Cart cart, CancellationToken cancellationToken);
    Task DeleteCartAsync(Cart cart, CancellationToken cancellationToken);
    Task<Cart> GetCartByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Cart> GetCartByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken);
    Task<IEnumerable<Cart>> GetCartsAsync(CancellationToken cancellationToken);
}
