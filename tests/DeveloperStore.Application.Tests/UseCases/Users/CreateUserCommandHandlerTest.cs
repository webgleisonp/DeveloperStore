using DeveloperStore.Application.Abstractions;
using DeveloperStore.Application.Usecases.Users;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.Errors;
using NSubstitute;

namespace DeveloperStore.Application.Tests.UseCases.Users;

public sealed class CreateUserCommandHandlerTest
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IUnityOfWork _unitOfWork = Substitute.For<IUnityOfWork>();
    private readonly CreateUserCommandHandler _handler;

    public CreateUserCommandHandlerTest() => _handler = new(_users, _unitOfWork);

    private static CreateUserCommand NewCommand(string email = "new.user@example.test") => new(
        email, "newuser01", "newpass001", new NameRequest("New", "User"),
        new AddressRequest("Springfield", "Main Street", 440, "12345", "1", "2"),
        "555-0100", Status.Active, Role.Admin);

    [Fact]
    public async Task Creates_user_when_email_is_available()
    {
        var command = NewCommand();
        _users.GetUserByEmailAsync(command.Email, Arg.Any<CancellationToken>()).Returns((User)null!);
        var result = await _handler.Handle(command, CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Equal(command.Email, result.Value.Email);
        await _users.Received(1).CreateNewUserAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Returns_failure_when_email_already_exists()
    {
        var command = NewCommand();
        _users.GetUserByEmailAsync(command.Email, Arg.Any<CancellationToken>()).Returns(TestEntityFactory.NewUser());
        var result = await _handler.Handle(command, CancellationToken.None);
        Assert.Equal(DomainErrors.User.UserExists, result.Error);
        await _users.DidNotReceive().CreateNewUserAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Propagates_repository_failure()
    {
        var command = NewCommand();
        _users.GetUserByEmailAsync(command.Email, Arg.Any<CancellationToken>()).Returns<Task<User>>(_ => throw new Exception("Database error"));
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command, CancellationToken.None));
    }
}
