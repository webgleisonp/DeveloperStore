using DeveloperStore.Application.Abstractions;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Authentication;

public sealed record AuthCommand(string UserName, string Password) : IValidatableRequest
{
    public Result IsValid()
    {
        if (string.IsNullOrEmpty(UserName)) return Result.Failure(UserErrors.UserNameRequired);
        if (string.IsNullOrEmpty(Password)) return Result.Failure(UserErrors.PasswordRequired);
        return Result.Success();
    }
}