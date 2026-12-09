using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.ValueObjects;

public sealed record Address
{
    private Address() { }

    private Address(string city, string street, int number, string postCode, string? latitude, string? longitude)
    {
        City = city;
        Street = street;
        Number = number;
        PostCode = postCode;
        Latitude = latitude;
        Longitude = longitude;
    }

    public string City { get; private set; } = null!;
    public string Street { get; private set; } = null!;
    public int Number { get; private set; }
    public string PostCode { get; private set; } = null!;
    public string? Latitude { get; private set; }
    public string? Longitude { get; private set; }

    public static Result<Address> Create(string? city, string? street, int number, string? postCode, string? latitude = null, string? longitude = null)
    {
        if (string.IsNullOrWhiteSpace(city))
            return Result.Failure<Address>(DomainErrors.Address.CityRequired);
        if (string.IsNullOrWhiteSpace(street))
            return Result.Failure<Address>(DomainErrors.Address.StreetRequired);
        if (number == 0)
            return Result.Failure<Address>(DomainErrors.Address.NumberRequired);
        if (string.IsNullOrWhiteSpace(postCode))
            return Result.Failure<Address>(DomainErrors.Address.PostCodeRequired);

        return Result.Success(new Address(city, street, number, postCode, latitude, longitude));
    }
}
