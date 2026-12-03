using Bogus;
using DeveloperStore.Application.Usecases.Users;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.ValueObjects;
using NSubstitute;

namespace DeveloperStore.Application.Tests.UseCases.Users;

public class GetUsersQueryHandlerTests
{
    private readonly IUserRepository _userRepository;
    private readonly GetUsersQueryHandler _handler;
    private readonly Faker _faker;

    public GetUsersQueryHandlerTests()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _handler = new GetUsersQueryHandler(_userRepository);

        _faker = new Faker();
    }

    [Fact]
    public async Task GetUsersQueryHandler_ShouldReturnPaginatedUsers_WhenUsersExist()
    {
        // Arrange
        var users = Enumerable.Range(0, 10).Select(_ => TestEntityFactory.NewUser()).ToList();
        var query = new GetUsersQuery(1, 5);

        _userRepository.GetUsersAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(users.AsEnumerable()));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotEmpty(result.Value);
        Assert.Equal(5, result.Value.Count());
    }

    [Fact]
    public async Task GetUsersQueryHandler_ShouldReturnFailure_WhenNoUsersExist()
    {
        // Arrange
        _userRepository.GetUsersAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Enumerable.Empty<User>()));

        var query = new GetUsersQuery(1, 5);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(DomainErrors.User.UsersTableIsEmpty, result.Error);
    }

    [Fact]
    public async Task GetUsersQueryHandler_ShouldReturnFailure_WhenPageIsZero()
    {
        // Arrange
        var users = Enumerable.Range(0, 10).Select(_ => TestEntityFactory.NewUser()).ToList();
        var query = new GetUsersQuery(0, 5);

        _userRepository.GetUsersAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(users.AsEnumerable()));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(DomainErrors.Pagination.InvalidPage, result.Error);
    }

    [Fact]
    public async Task GetUsersQueryHandler_ShouldReturnFailure_WhenPageSizeIsZero()
    {
        // Arrange
        var users = Enumerable.Range(0, 10).Select(_ => TestEntityFactory.NewUser()).ToList();
        var query = new GetUsersQuery(1, 0);

        _userRepository.GetUsersAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(users.AsEnumerable()));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(DomainErrors.Pagination.InvalidPageSize, result.Error);
    }

    [Fact]
    public async Task GetUsersQueryHandler_ShouldReturnFailure_WhenPageExceedsTotalPages()
    {
        // Arrange
        var users = Enumerable.Range(0, 3).Select(_ => TestEntityFactory.NewUser()).ToList();
        _userRepository.GetUsersAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(users.AsEnumerable()));

        var query = new GetUsersQuery(5, 3);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Page 5 exceeds the total number of pages (1)", result.Error.Message);
    }

    [Fact]
    public async Task GetUsersQueryHandler_ShouldReturnOrderedUsers_WhenOrderIsProvided()
    {
        // Arrange
        var users = Enumerable.Range(0, 5).Select(_ => TestEntityFactory.NewUser()).ToList().OrderBy(u => u.Name.FirstName).ToList();
        _userRepository.GetUsersAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(users.AsEnumerable()));

        var query = new GetUsersQuery { Order = "name asc" };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(users.Select(u => u.Name.FirstName), result.Value.Select(u => u.Name.FirstName));
    }

    [Fact]
    public async Task GetUsersQueryHandler_ShouldThrowException_WhenRepositoryFails()
    {
        // Arrange
        _userRepository.GetUsersAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException<IEnumerable<User>>(new Exception("Database error")));

        var query = new GetUsersQuery { Page = 1, PageSize = 5 };

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(query, CancellationToken.None));
    }
}
