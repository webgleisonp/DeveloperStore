namespace DeveloperStore.Domain.Shared;

public interface IUpdatable
{
    DateTimeOffset? UpdatedAt { get; }
    Guid? UpdatedBy { get; }
}
