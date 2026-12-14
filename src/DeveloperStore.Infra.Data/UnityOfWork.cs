using DeveloperStore.Application.Shared.Abstractions;

namespace DeveloperStore.Infra.Data;

internal sealed class UnityOfWork(IApplicationDbContext dbContext) : IUnityOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}