using DeveloperStore.Application.Abstractions;
using DeveloperStore.Domain.Shared;
using Microsoft.Extensions.Logging;

namespace DeveloperStore.Application;

internal sealed class CommandExecutor(ILogger<CommandExecutor> logger) : ICommandExecutor
{
    public async Task<TResponse> ExecuteAsync<TRequest, TResponse>(
        TRequest request,
        Func<TRequest, CancellationToken, Task<TResponse>> handler,
        CancellationToken cancellationToken)
        where TResponse : Result
    {
        logger.LogInformation("Executing command of type {CommandType}", typeof(TRequest).Name);

        if (request is IValidatableRequest validatable)
        {
            var validation = validatable.IsValid();
            if (validation.IsFailure)
            {
                logger.LogWarning("Command failed validation: {Error}", validation.Error);
                return CreateFailure<TResponse>(validation.Error);
            }
        }

        var result = await handler(request, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogWarning("Command execution failed: {Error}", result.Error);
        }
        else
        {
            logger.LogInformation("Command executed successfully");
        }

        return result;
    }

    private static TResponse CreateFailure<TResponse>(Error error) where TResponse : Result
    {
        if (typeof(TResponse) == typeof(Result))
            return (TResponse)(object)Result.Failure(error);

        var valueType = typeof(TResponse).GetGenericArguments()[0];
        var failureFactory = typeof(Result).GetMethods()
            .Single(method => method.Name == nameof(Result.Failure) && method.IsGenericMethodDefinition);
        return (TResponse)failureFactory.MakeGenericMethod(valueType).Invoke(null, [error])!;
    }
}