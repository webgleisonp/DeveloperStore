namespace DeveloperStore.Domain.Shared;

public interface IDeletable
{
    DateTimeOffset? DeletedAt { get; }
    Guid? DeletedBy { get; }
}
