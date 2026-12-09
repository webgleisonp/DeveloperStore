using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Abstractions.Services;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Services;

internal sealed class CustomerService(
    ICustomerRepository customerRepository,
    IOrderRepository orderRepository) : ICustomerService
{
    public async Task<bool> ExistsByKeycloakUserIdAsync(
        Guid keycloakUserId,
        CancellationToken cancellationToken = default)
    {
        if (keycloakUserId == Guid.Empty)
            return false;

        var customer = await customerRepository.GetByKeycloakUserIdAsync(keycloakUserId, cancellationToken);
        return customer is not null;
    }

    public async Task<Result> EnsureCanDeleteAsync(
        Customer customer,
        CancellationToken cancellationToken = default)
    {
        if (customer is null)
            return Result.Failure(DomainErrors.Customer.CustomerNotFound);

        var hasActiveOrders = await orderRepository.HasActiveOrdersByCustomerIdAsync(customer.Id, cancellationToken);
        return customer.CanDelete(hasActiveOrders);
    }
}
