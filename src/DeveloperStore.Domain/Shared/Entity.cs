namespace DeveloperStore.Domain.Shared;

public abstract class Entity : ICreatable, IUpdatable, IDeletable
{
    protected Entity() { }

    protected Entity(Guid id) => Id = id;

    public Guid Id { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
    public Guid CreatedBy { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    public Guid? UpdatedBy { get; private set; }
    public DateTimeOffset? DeletedAt { get; private set; }
    public Guid? DeletedBy { get; private set; }
}
