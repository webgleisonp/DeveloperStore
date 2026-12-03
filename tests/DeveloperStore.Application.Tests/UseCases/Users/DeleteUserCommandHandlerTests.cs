using DeveloperStore.Application.Abstractions;
using DeveloperStore.Application.Usecases.Users;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using NSubstitute;

namespace DeveloperStore.Application.Tests.UseCases.Users;

public sealed class DeleteUserCommandHandlerTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IUnityOfWork _unitOfWork = Substitute.For<IUnityOfWork>();
    private readonly DeleteUserCommandHandler _handler;

    public DeleteUserCommandHandlerTests() => _handler = new(_users, _unitOfWork);

    [Fact]
    public async Task Deletes_existing_user()
    {
        var user = TestEntityFactory.NewUser();
        _users.GetUserByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        var result = await _handler.Handle(new(user.Id), CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Equal(user.Id, result.Value.Id);
        await _users.Received(1).DeleteUserAsync(user, Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Returns_failure_when_user_is_missing()
    {
        var id = Guid.NewGuid();
        _users.GetUserByIdAsync(id, Arg.Any<CancellationToken>()).Returns((User)null!);
        var result = await _handler.Handle(new(id), CancellationToken.None);
        Assert.Equal(DomainErrors.User.UserNotFound, result.Error);
        await _users.DidNotReceive().DeleteUserAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }
}
