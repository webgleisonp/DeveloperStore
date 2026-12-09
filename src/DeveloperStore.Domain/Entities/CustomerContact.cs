using System.Net.Mail;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Entities;

public sealed class CustomerContact : Entity
{
    private CustomerContact() { }

    private CustomerContact(Guid id) : base(id) { }

    public Guid CustomerId { get; private set; }
    public string Email { get; private set; } = null!;
    public string Phone { get; private set; } = null!;
    public bool IsPrincipal { get; private set; }
    public bool IsActive { get; private set; }

    public static Result<CustomerContact> Create(string? email, string? phone, bool isPrincipal = false)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Result.Failure<CustomerContact>(DomainErrors.CustomerContact.EmailRequired);

        var trimmedEmail = email.Trim();
        if (!MailAddress.TryCreate(trimmedEmail, out _))
            return Result.Failure<CustomerContact>(DomainErrors.CustomerContact.EmailInvalid);

        if (string.IsNullOrWhiteSpace(phone))
            return Result.Failure<CustomerContact>(DomainErrors.CustomerContact.PhoneRequired);

        return Result.Success(new CustomerContact(Guid.NewGuid())
        {
            Email = trimmedEmail,
            Phone = phone.Trim(),
            IsPrincipal = isPrincipal,
            IsActive = true
        });
    }

    internal void AttachTo(Customer customer)
    {
        CustomerId = customer.Id;
    }

    internal void MarkAsPrincipal() => IsPrincipal = true;

    internal void UnmarkPrincipal() => IsPrincipal = false;

    internal void Deactivate()
    {
        IsActive = false;
        IsPrincipal = false;
    }
}
