using System.Net.Mail;
using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Domain.Entities;

public class User : AggregateRoot
{
    private User() { Carts = []; }
    private User(Guid id) : base(id) { Carts = []; }

    public string Email { get; private set; } = null!;
    public string UserName { get; private set; } = null!;
    public string Password { get; private set; } = null!;
    public Name Name { get; private set; } = null!;
    public Address Address { get; private set; } = null!;
    public string Phone { get; private set; } = null!;
    public Status Status { get; private set; }
    public Role Role { get; private set; }
    public virtual ICollection<Cart> Carts { get; private set; }

    public static Result<User> Create(string? email, string? userName, string? password, Name? name, Address? address, string? phone, Status status, Role role)
    {
        var emailResult = ValidateEmail(email);
        if (emailResult.IsFailure) return Result.Failure<User>(emailResult.Error);
        var userNameResult = ValidateUserName(userName);
        if (userNameResult.IsFailure) return Result.Failure<User>(userNameResult.Error);
        var passwordResult = ValidatePassword(password);
        if (passwordResult.IsFailure) return Result.Failure<User>(passwordResult.Error);
        if (name is null) return Result.Failure<User>(UserErrors.NameRequired);
        if (address is null) return Result.Failure<User>(UserErrors.AddressRequired);
        var phoneResult = ValidatePhone(phone);
        if (phoneResult.IsFailure) return Result.Failure<User>(phoneResult.Error);
        var statusResult = ValidateStatus(status);
        if (statusResult.IsFailure) return Result.Failure<User>(statusResult.Error);
        var roleResult = ValidateRole(role);
        if (roleResult.IsFailure) return Result.Failure<User>(roleResult.Error);

        var user = new User(Guid.NewGuid())
        {
            Email = email!, UserName = userName!, Password = password!, Name = name,
            Address = address, Phone = phone!, Status = status, Role = role
        };
        return Result.Success(user);
    }

    public Result SetEmail(string? value) { var result = ValidateEmail(value); if (result.IsSuccess) Email = value!; return result; }
    public Result SetUserName(string? value) { var result = ValidateUserName(value); if (result.IsSuccess) UserName = value!; return result; }
    public Result SetPassword(string? value) { var result = ValidatePassword(value); if (result.IsSuccess) Password = value!; return result; }
    public Result SetName(Name? value) { if (value is null) return Result.Failure(UserErrors.NameRequired); Name = value; return Result.Success(); }
    public Result SetAddress(Address? value) { if (value is null) return Result.Failure(UserErrors.AddressRequired); Address = value; return Result.Success(); }
    public Result SetPhone(string? value) { var result = ValidatePhone(value); if (result.IsSuccess) Phone = value!; return result; }
    public Result SetStatus(Status value) { var result = ValidateStatus(value); if (result.IsSuccess) Status = value; return result; }
    public Result SetRole(Role value) { var result = ValidateRole(value); if (result.IsSuccess) Role = value; return result; }

    public static Result ValidateEmail(string? value) =>
        string.IsNullOrWhiteSpace(value) ? Result.Failure(UserErrors.EmailRequired) :
        !MailAddress.TryCreate(value, out _) ? Result.Failure(UserErrors.EmailInvalid) : Result.Success();

    public static Result ValidateUserName(string? value) =>
        string.IsNullOrWhiteSpace(value) ? Result.Failure(UserErrors.UserNameRequired) :
        value.Length is < 8 or > 12 ? Result.Failure(UserErrors.UserNameLength) : Result.Success();

    public static Result ValidatePassword(string? value) =>
        string.IsNullOrWhiteSpace(value) ? Result.Failure(UserErrors.PasswordRequired) :
        value.Length is < 8 or > 12 ? Result.Failure(UserErrors.PasswordLength) : Result.Success();

    private static Result ValidatePhone(string? value) =>
        string.IsNullOrWhiteSpace(value) ? Result.Failure(UserErrors.PhoneRequired) : Result.Success();

    private static Result ValidateStatus(Status value) =>
        Enum.IsDefined(value) ? Result.Success() : Result.Failure(UserErrors.StatusInvalid);

    private static Result ValidateRole(Role value) =>
        Enum.IsDefined(value) ? Result.Success() : Result.Failure(UserErrors.RoleInvalid);
}
