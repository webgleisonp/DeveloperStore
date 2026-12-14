namespace DeveloperStore.Application.Shared.Abstractions;

public interface IUnityOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}