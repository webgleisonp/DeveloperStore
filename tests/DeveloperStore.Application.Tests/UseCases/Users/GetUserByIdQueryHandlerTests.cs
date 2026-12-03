using DeveloperStore.Application.Usecases.Users;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using NSubstitute;

namespace DeveloperStore.Application.Tests.UseCases.Users;

public sealed class GetUserByIdQueryHandlerTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly GetUserByIdQueryHandler _handler;

    public GetUserByIdQueryHandlerTests() => _handler = new(_users);

    [Fact]
    public async Task Returns_user_when_found()
    {
        var user = TestEntityFactory.NewUser();
        _users.GetUserByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        var result = await _handler.Handle(new(user.Id), CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Equal(user.Id, result.Value.Id);
        Assert.Equal(user.Email, result.Value.Email);
    }

    [Fact]
    public async Task Returns_not_found_when_user_is_missing()
    {
        var id = Guid.NewGuid();
        _users.GetUserByIdAsync(id, Arg.Any<CancellationToken>()).Returns((User)null!);
        var result = await _handler.Handle(new(id), CancellationToken.None);
        Assert.Equal(DomainErrors.User.UserNotFound, result.Error);
    }

    [Fact]
    public async Task Propagates_repository_failure()
    {
        var id = Guid.NewGuid();
        _users.GetUserByIdAsync(id, Arg.Any<CancellationToken>()).Returns<Task<User>>(_ => throw new Exception("Database error"));
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(new(id), CancellationToken.None));
    }
}
