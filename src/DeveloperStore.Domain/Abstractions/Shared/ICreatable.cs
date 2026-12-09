namespace DeveloperStore.Domain.Shared;

public interface ICreatable
{
    DateTimeOffset CreatedAt { get; }
    Guid CreatedBy { get; }
}
