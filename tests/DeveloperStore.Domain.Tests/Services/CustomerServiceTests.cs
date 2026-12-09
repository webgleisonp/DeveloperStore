using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Services;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Domain.Tests.Services;

public sealed class CustomerServiceTests
{
    private sealed class FakeCustomerRepository(Customer? existing = null) : ICustomerRepository
    {
        public Task AddAsync(Customer customer, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(existing);
        public Task<Customer?> GetByKeycloakUserIdAsync(Guid keycloakUserId, CancellationToken cancellationToken = default) =>
            Task.FromResult(existing is not null && existing.KeycloakUserId == keycloakUserId ? existing : null);
        public Task UpdateAsync(Customer customer, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class FakeOrderRepository(bool hasActiveOrders) : IOrderRepository
    {
        public Task AddAsync(Order order, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<Order?>(null);
        public Task<Order?> GetByCartIdAsync(Guid cartId, CancellationToken cancellationToken = default) => Task.FromResult<Order?>(null);
        public Task<IReadOnlyCollection<Order>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyCollection<Order>>([]);
        public Task<bool> HasActiveOrdersByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default) =>
            Task.FromResult(hasActiveOrders);
        public Task UpdateAsync(Order order, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    [Fact]
    public async Task ExistsByKeycloakUserIdAsync_ShouldReturnExpectedResult()
    {
        var keycloakId = Guid.NewGuid();
        var customer = Customer.Create(keycloakId, Name.Create("Ana", "Silva").Value, "ana@example.com").Value;
        var service = new CustomerService(new FakeCustomerRepository(customer), new FakeOrderRepository(false));

        Assert.True(await service.ExistsByKeycloakUserIdAsync(keycloakId));
        Assert.False(await service.ExistsByKeycloakUserIdAsync(Guid.NewGuid()));
        Assert.False(await service.ExistsByKeycloakUserIdAsync(Guid.Empty));
    }

    [Fact]
    public async Task EnsureCanDeleteAsync_WhenActiveOrdersExist_ShouldFail()
    {
        var customer = Customer.Create(Guid.NewGuid(), Name.Create("Ana", "Silva").Value, "ana@example.com").Value;
        var service = new CustomerService(new FakeCustomerRepository(customer), new FakeOrderRepository(true));

        var result = await service.EnsureCanDeleteAsync(customer);

        Assert.True(result.IsFailure);
        Assert.Equal(DomainErrors.Customer.HasActiveOrders, result.Error);
    }

    [Fact]
    public async Task EnsureCanDeleteAsync_WhenNoActiveOrders_ShouldSucceed()
    {
        var customer = Customer.Create(Guid.NewGuid(), Name.Create("Ana", "Silva").Value, "ana@example.com").Value;
        var service = new CustomerService(new FakeCustomerRepository(customer), new FakeOrderRepository(false));

        var result = await service.EnsureCanDeleteAsync(customer);

        Assert.True(result.IsSuccess);
    }
}
