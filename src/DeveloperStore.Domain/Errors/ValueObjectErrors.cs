using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Errors;

public static class ValueObjectErrors
{
    public static Error FirstNameRequired => new("400", "FirstName is required.");
    public static Error LastNameRequired => new("400", "LastName is required.");
    public static Error NamesMustDiffer => new("400", "FirstName and LastName must be different.");
    public static Error CityRequired => new("400", "City is required.");
    public static Error StreetRequired => new("400", "Street is required.");
    public static Error AddressNumberRequired => new("400", "Number is required.");
    public static Error PostCodeRequired => new("400", "PostCode is required.");
}
