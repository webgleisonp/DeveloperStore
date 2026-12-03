using DeveloperStore.Application.Abstractions;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Application.Usecases.Users;

public sealed class CreateUserCommandHandler(IUserRepository userRepository, IUnityOfWork unitOfWork)
{
    public async Task<Result<UserResponse>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        if (request.Name is null) return Result.Failure<UserResponse>(UserErrors.NameRequired);
        if (request.Address is null) return Result.Failure<UserResponse>(UserErrors.AddressRequired);
        var name = Name.Create(request.Name.FirstName, request.Name.LastName);
        if (name.IsFailure) return Result.Failure<UserResponse>(name.Error);
        var address = Address.Create(request.Address.City, request.Address.Street, request.Address.Number, request.Address.PostCode, request.Address.Latitude, request.Address.Longitude);
        if (address.IsFailure) return Result.Failure<UserResponse>(address.Error);
        var user = User.Create(request.Email, request.UserName, request.Password, name.Value, address.Value, request.Phone, request.Status, request.Role);
        if (user.IsFailure) return Result.Failure<UserResponse>(user.Error);

        if (await userRepository.GetUserByEmailAsync(request.Email, cancellationToken) is not null)
            return Result.Failure<UserResponse>(DomainErrors.User.UserExists);

        await userRepository.CreateNewUserAsync(user.Value, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(ToResponse(user.Value));
    }

    private static UserResponse ToResponse(User user) => new(user.Id, user.Email, user.UserName, user.Password, user.Name, user.Address, user.Phone, user.Status, user.Role);
}
