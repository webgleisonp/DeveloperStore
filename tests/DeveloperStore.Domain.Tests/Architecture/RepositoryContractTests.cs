using System.Reflection;
using DeveloperStore.Domain.Abstractions.Repositories;

namespace DeveloperStore.Domain.Tests.Architecture;

public sealed class RepositoryContractTests
{
    [Fact]
    public void CartRepositoryIsAvailableAsAggregateRootContract()
    {
        Assert.Contains(
            typeof(DeveloperStore.Domain.Shared.Entity).Assembly.GetTypes(),
            type => type.Name == nameof(ICartRepository));
    }

    [Fact]
    public void CartItemRepositoryIsNotExposedByDomain()
    {
        var types = typeof(DeveloperStore.Domain.Shared.Entity).Assembly.GetTypes();

        Assert.DoesNotContain(types, type => type.Name == "ICartItemsRepository");
    }

    [Fact]
    public void CartRepositoryQueriesByCustomerId()
    {
        var method = typeof(ICartRepository).GetMethod(nameof(ICartRepository.GetCartByCustomerIdAsync));

        Assert.NotNull(method);
        Assert.Equal(typeof(Guid), method!.GetParameters()[0].ParameterType);
    }
}
