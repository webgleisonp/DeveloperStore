using DeveloperStore.Domain.Entities;

namespace DeveloperStore.Domain.Abstractions.Repositories;

public interface IShippingRepository
{
    Task AddAsync(Shipping shipping, CancellationToken cancellationToken = default);
    Task<Shipping?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Shipping>> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task UpdateAsync(Shipping shipping, CancellationToken cancellationToken = default);
}
