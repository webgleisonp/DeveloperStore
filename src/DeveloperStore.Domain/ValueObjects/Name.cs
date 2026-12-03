using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.ValueObjects;

public sealed record Name
{
    private Name() { }

    private Name(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;

    public static Result<Name> Create(string? firstName, string? lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            return Result.Failure<Name>(ValueObjectErrors.FirstNameRequired);
        if (string.IsNullOrWhiteSpace(lastName))
            return Result.Failure<Name>(ValueObjectErrors.LastNameRequired);
        if (lastName == firstName)
            return Result.Failure<Name>(ValueObjectErrors.NamesMustDiffer);

        return Result.Success(new Name(firstName, lastName));
    }
}