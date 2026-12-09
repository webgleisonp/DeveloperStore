using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Abstractions.Services;

public interface ICustomerService
{
    Task<bool> ExistsByKeycloakUserIdAsync(Guid keycloakUserId, CancellationToken cancellationToken = default);
    Task<Result> EnsureCanDeleteAsync(Customer customer, CancellationToken cancellationToken = default);
}
