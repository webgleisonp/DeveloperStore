using System.Net.Mail;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Domain.Entities;

public sealed class Customer : AggregateRoot
{
    private readonly List<CustomerAddress> _addresses = [];
    private readonly List<CustomerContact> _contacts = [];

    private Customer() { }

    private Customer(Guid id) : base(id) { }

    public Guid KeycloakUserId { get; private set; }
    public Name Name { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string? Phone { get; private set; }
    public IReadOnlyCollection<CustomerAddress> Addresses => _addresses.AsReadOnly();
    public IReadOnlyCollection<CustomerContact> Contacts => _contacts.AsReadOnly();

    public static Result<Customer> Create(
        Guid keycloakUserId,
        Name? name,
        string? email,
        string? phone = null)
    {
        if (keycloakUserId == Guid.Empty)
            return Result.Failure<Customer>(DomainErrors.Customer.KeycloakUserIdRequired);

        if (name is null)
            return Result.Failure<Customer>(DomainErrors.Customer.NameRequired);

        if (string.IsNullOrWhiteSpace(email))
            return Result.Failure<Customer>(DomainErrors.Customer.EmailRequired);

        var trimmedEmail = email.Trim();
        if (!MailAddress.TryCreate(trimmedEmail, out _))
            return Result.Failure<Customer>(DomainErrors.Customer.EmailInvalid);

        return Result.Success(new Customer(Guid.NewGuid())
        {
            KeycloakUserId = keycloakUserId,
            Name = name,
            Email = trimmedEmail,
            Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim()
        });
    }

    public Result AddAddress(CustomerAddress? address)
    {
        if (address is null)
            return Result.Failure(DomainErrors.Customer.AddressRequired);

        if (address.IsPrincipal)
        {
            foreach (var existing in _addresses.Where(a => a.IsActive && a.IsPrincipal))
            {
                existing.UnmarkPrincipal();
            }
        }

        address.AttachTo(this);
        _addresses.Add(address);
        return Result.Success();
    }

    public Result SetPrincipalAddress(Guid addressId)
    {
        var target = _addresses.FirstOrDefault(a => a.Id == addressId && a.IsActive);
        if (target is null)
            return Result.Failure(DomainErrors.Customer.AddressNotFound);

        foreach (var existing in _addresses.Where(a => a.IsActive && a.IsPrincipal && a.Id != addressId))
        {
            existing.UnmarkPrincipal();
        }

        target.MarkAsPrincipal();
        return Result.Success();
    }

    public Result RemoveAddress(Guid addressId)
    {
        var target = _addresses.FirstOrDefault(a => a.Id == addressId && a.IsActive);
        if (target is null)
            return Result.Failure(DomainErrors.Customer.AddressNotFound);

        if (target.IsPrincipal)
            return Result.Failure(DomainErrors.Customer.CannotRemovePrincipalAddress);

        target.Deactivate();
        return Result.Success();
    }

    public Result AddContact(CustomerContact? contact)
    {
        if (contact is null)
            return Result.Failure(DomainErrors.Customer.ContactRequired);

        if (contact.IsPrincipal)
        {
            foreach (var existing in _contacts.Where(c => c.IsActive && c.IsPrincipal))
            {
                existing.UnmarkPrincipal();
            }
        }

        contact.AttachTo(this);
        _contacts.Add(contact);
        return Result.Success();
    }

    public Result SetPrincipalContact(Guid contactId)
    {
        var target = _contacts.FirstOrDefault(c => c.Id == contactId && c.IsActive);
        if (target is null)
            return Result.Failure(DomainErrors.Customer.ContactNotFound);

        foreach (var existing in _contacts.Where(c => c.IsActive && c.IsPrincipal && c.Id != contactId))
        {
            existing.UnmarkPrincipal();
        }

        target.MarkAsPrincipal();
        return Result.Success();
    }

    public Result RemoveContact(Guid contactId)
    {
        var target = _contacts.FirstOrDefault(c => c.Id == contactId && c.IsActive);
        if (target is null)
            return Result.Failure(DomainErrors.Customer.ContactNotFound);

        if (target.IsPrincipal)
            return Result.Failure(DomainErrors.Customer.CannotRemovePrincipalContact);

        target.Deactivate();
        return Result.Success();
    }

    public Result CanDelete(bool hasActiveOrders)
    {
        if (hasActiveOrders)
            return Result.Failure(DomainErrors.Customer.HasActiveOrders);

        return Result.Success();
    }
}
