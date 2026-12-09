using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Domain.Tests.Entities;

public sealed class CustomerTests
{
    private static Name CreateValidName() => Name.Create("Ana", "Silva").Value;

    private static Address CreateValidAddress(int number = 100) =>
        Address.Create("São Paulo", "Av. Paulista", number, "01310-100").Value;

    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        var keycloakId = Guid.NewGuid();
        var result = Customer.Create(keycloakId, CreateValidName(), "ana.silva@example.com", "11999999999");

        Assert.True(result.IsSuccess);
        Assert.Equal(keycloakId, result.Value.KeycloakUserId);
        Assert.Equal("ana.silva@example.com", result.Value.Email);
        Assert.Equal("11999999999", result.Value.Phone);
        Assert.Empty(result.Value.Addresses);
        Assert.Empty(result.Value.Contacts);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithMissingEmail_ShouldFail(string? email)
    {
        var result = Customer.Create(Guid.NewGuid(), CreateValidName(), email);

        Assert.True(result.IsFailure);
        Assert.Equal(DomainErrors.Customer.EmailRequired, result.Error);
    }

    [Fact]
    public void Create_WithInvalidEmailFormat_ShouldFail()
    {
        var result = Customer.Create(Guid.NewGuid(), CreateValidName(), "invalid-email");

        Assert.True(result.IsFailure);
        Assert.Equal(DomainErrors.Customer.EmailInvalid, result.Error);
    }

    [Fact]
    public void Create_WithEmptyKeycloakUserId_ShouldFail()
    {
        var result = Customer.Create(Guid.Empty, CreateValidName(), "ana@example.com");

        Assert.True(result.IsFailure);
        Assert.Equal(DomainErrors.Customer.KeycloakUserIdRequired, result.Error);
    }

    [Fact]
    public void AddAddress_WhenNewAddressIsPrincipal_ShouldUnmarkPreviousPrincipal()
    {
        var customer = Customer.Create(Guid.NewGuid(), CreateValidName(), "ana@example.com").Value;
        var first = CustomerAddress.Create(CreateValidAddress(100), isPrincipal: true).Value;
        var second = CustomerAddress.Create(CreateValidAddress(200), isPrincipal: true).Value;

        Assert.True(customer.AddAddress(first).IsSuccess);
        Assert.True(customer.AddAddress(second).IsSuccess);

        Assert.False(first.IsPrincipal);
        Assert.True(second.IsPrincipal);
        Assert.Equal(customer.Id, first.CustomerId);
        Assert.Equal(customer.Id, second.CustomerId);
    }

    [Fact]
    public void SetPrincipalAddress_ShouldPromoteTargetAndUnmarkPrevious()
    {
        var customer = Customer.Create(Guid.NewGuid(), CreateValidName(), "ana@example.com").Value;
        var first = CustomerAddress.Create(CreateValidAddress(100), isPrincipal: true).Value;
        var second = CustomerAddress.Create(CreateValidAddress(200), isPrincipal: false).Value;
        customer.AddAddress(first);
        customer.AddAddress(second);

        var result = customer.SetPrincipalAddress(second.Id);

        Assert.True(result.IsSuccess);
        Assert.False(first.IsPrincipal);
        Assert.True(second.IsPrincipal);
    }

    [Fact]
    public void RemoveAddress_WhenOnlyPrincipalActive_ShouldFail()
    {
        var customer = Customer.Create(Guid.NewGuid(), CreateValidName(), "ana@example.com").Value;
        var principal = CustomerAddress.Create(CreateValidAddress(100), isPrincipal: true).Value;
        customer.AddAddress(principal);

        var result = customer.RemoveAddress(principal.Id);

        Assert.True(result.IsFailure);
        Assert.Equal(DomainErrors.Customer.CannotRemovePrincipalAddress, result.Error);
        Assert.True(principal.IsActive);
        Assert.True(principal.IsPrincipal);
    }

    [Fact]
    public void RemoveAddress_WhenNonPrincipal_ShouldDeactivate()
    {
        var customer = Customer.Create(Guid.NewGuid(), CreateValidName(), "ana@example.com").Value;
        var principal = CustomerAddress.Create(CreateValidAddress(100), isPrincipal: true).Value;
        var secondary = CustomerAddress.Create(CreateValidAddress(200), isPrincipal: false).Value;
        customer.AddAddress(principal);
        customer.AddAddress(secondary);

        var result = customer.RemoveAddress(secondary.Id);

        Assert.True(result.IsSuccess);
        Assert.False(secondary.IsActive);
    }

    [Fact]
    public void AddAndRemoveContact_ShouldEnforceSinglePrincipalAndBlockRemovingPrincipal()
    {
        var customer = Customer.Create(Guid.NewGuid(), CreateValidName(), "ana@example.com").Value;
        var c1 = CustomerContact.Create("c1@example.com", "11911111111", isPrincipal: true).Value;
        var c2 = CustomerContact.Create("c2@example.com", "11922222222", isPrincipal: true).Value;

        Assert.True(customer.AddContact(c1).IsSuccess);
        Assert.True(customer.AddContact(c2).IsSuccess);
        Assert.False(c1.IsPrincipal);
        Assert.True(c2.IsPrincipal);

        var removePrincipal = customer.RemoveContact(c2.Id);
        Assert.True(removePrincipal.IsFailure);
        Assert.Equal(DomainErrors.Customer.CannotRemovePrincipalContact, removePrincipal.Error);

        var removeSecondary = customer.RemoveContact(c1.Id);
        Assert.True(removeSecondary.IsSuccess);
        Assert.False(c1.IsActive);
    }

    [Fact]
    public void CanDelete_WhenHasActiveOrders_ShouldFail()
    {
        var customer = Customer.Create(Guid.NewGuid(), CreateValidName(), "ana@example.com").Value;

        var blocked = customer.CanDelete(hasActiveOrders: true);
        var allowed = customer.CanDelete(hasActiveOrders: false);

        Assert.True(blocked.IsFailure);
        Assert.Equal(DomainErrors.Customer.HasActiveOrders, blocked.Error);
        Assert.True(allowed.IsSuccess);
    }
}
