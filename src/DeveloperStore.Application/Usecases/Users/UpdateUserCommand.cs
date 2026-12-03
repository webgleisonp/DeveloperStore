using DeveloperStore.Application.Abstractions;
using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Users;

public sealed record UpdateUserCommand(Guid Id, string Email, string UserName, string Password, NameRequest Name, AddressRequest Address, string Phone, Status Status, Role Role) : IValidatableRequest
{
    public Result IsValid()
    {
        if (Id == Guid.Empty) return Result.Failure(DomainErrors.Request.IdRequired);
        if (Status == default) return Result.Failure(UserErrors.StatusRequired);
        return Role == default ? Result.Failure(UserErrors.RoleRequired) : Result.Success();
    }
}
