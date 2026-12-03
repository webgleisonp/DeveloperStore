using DeveloperStore.Application.Abstractions;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Application.Usecases.Users;

public sealed class UpdateUserCommandHandler(IUserRepository userRepository, IUnityOfWork unityOfWork)
{
    public async Task<Result<UserResponse>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        if (request.Name is null) return Result.Failure<UserResponse>(UserErrors.NameRequired);
        if (request.Address is null) return Result.Failure<UserResponse>(UserErrors.AddressRequired);
        var name = Name.Create(request.Name.FirstName, request.Name.LastName);
        if (name.IsFailure) return Result.Failure<UserResponse>(name.Error);
        var address = Address.Create(request.Address.City, request.Address.Street, request.Address.Number, request.Address.PostCode, request.Address.Latitude, request.Address.Longitude);
        if (address.IsFailure) return Result.Failure<UserResponse>(address.Error);
        var candidate = User.Create(request.Email, request.UserName, request.Password, name.Value, address.Value, request.Phone, request.Status, request.Role);
        if (candidate.IsFailure) return Result.Failure<UserResponse>(candidate.Error);

        var user = await userRepository.GetUserByIdAsync(request.Id, cancellationToken);
        if (user is null) return Result.Failure<UserResponse>(DomainErrors.User.UserNotFound);

        user.SetEmail(candidate.Value.Email);
        user.SetUserName(candidate.Value.UserName);
        user.SetPassword(candidate.Value.Password);
        user.SetName(candidate.Value.Name);
        user.SetAddress(candidate.Value.Address);
        user.SetPhone(candidate.Value.Phone);
        user.SetStatus(candidate.Value.Status);
        user.SetRole(candidate.Value.Role);

        await userRepository.UpdateUserAsync(user, cancellationToken);
        await unityOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(new UserResponse(user.Id, user.Email, user.UserName, user.Password, user.Name, user.Address, user.Phone, user.Status, user.Role));
    }
}
