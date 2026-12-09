using System.Reflection;

namespace DeveloperStore.Domain.Tests.Architecture;

public sealed class DomainDependencyTests
{
    [Fact]
    public void DomainAssemblyHasNoExternalProjectReferences()
    {
        var domainAssembly = typeof(DeveloperStore.Domain.Shared.Entity).Assembly;

        var forbiddenAssemblies = domainAssembly
            .GetReferencedAssemblies()
            .Select(reference => reference.Name ?? string.Empty)
            .Where(name =>
                name.StartsWith("DeveloperStore.Application", StringComparison.Ordinal) ||
                name.StartsWith("DeveloperStore.Infra", StringComparison.Ordinal) ||
                name.StartsWith("DeveloperStore.Presentation", StringComparison.Ordinal) ||
                name.Equals("Microsoft.EntityFrameworkCore", StringComparison.Ordinal))
            .ToArray();

        Assert.Empty(forbiddenAssemblies);
    }

    [Fact]
    public void DomainAssemblyDoesNotExposeCartItemRepository()
    {
        var domainAssembly = typeof(DeveloperStore.Domain.Shared.Entity).Assembly;

        Assert.DoesNotContain(
            domainAssembly.GetTypes(),
            type => type.Name.Equals("ICartItemsRepository", StringComparison.Ordinal));
    }
}
