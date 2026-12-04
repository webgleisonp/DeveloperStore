namespace DeveloperStore.Domain.Shared;

public abstract class AggregateRoot : Entity
{
    protected AggregateRoot() { }

    protected AggregateRoot(Guid id) : base(id) { }
}
