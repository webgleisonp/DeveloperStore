using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Domain.Entities;

public sealed class CustomerAddress : Entity
{
    private CustomerAddress() { }

    private CustomerAddress(Guid id) : base(id) { }

    public Guid CustomerId { get; private set; }
    public Address Address { get; private set; } = null!;
    public bool IsPrincipal { get; private set; }
    public bool IsActive { get; private set; }

    public static Result<CustomerAddress> Create(Address? address, bool isPrincipal = false)
    {
        if (address is null)
            return Result.Failure<CustomerAddress>(DomainErrors.CustomerAddress.AddressRequired);

        return Result.Success(new CustomerAddress(Guid.NewGuid())
        {
            Address = address,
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
