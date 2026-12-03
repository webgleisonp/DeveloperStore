using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Errors;

public static class UserErrors
{
    public static Error EmailRequired => new("400", "Email is required.");
    public static Error EmailInvalid => new("400", "Email must be a valid email address.");
    public static Error UserNameRequired => new("400", "UserName is required.");
    public static Error UserNameLength => new("400", "UserName must be between 8 and 12 characters.");
    public static Error PasswordRequired => new("400", "Password is required.");
    public static Error PasswordLength => new("400", "Password must be between 8 and 12 characters.");
    public static Error NameRequired => new("400", "Name is required.");
    public static Error AddressRequired => new("400", "Address is required.");
    public static Error PhoneRequired => new("400", "Phone is required.");
    public static Error StatusInvalid => new("400", "Status is invalid.");
    public static Error RoleInvalid => new("400", "Role is invalid.");
    public static Error StatusRequired => new("400", "Status is required.");
    public static Error RoleRequired => new("400", "Role is required.");
}
