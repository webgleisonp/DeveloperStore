using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Abstractions;

public interface ICommandExecutor
{
    Task<TResponse> ExecuteAsync<TRequest, TResponse>(
        TRequest request,
        Func<TRequest, CancellationToken, Task<TResponse>> handler,
        CancellationToken cancellationToken)
        where TResponse : Result;
}
