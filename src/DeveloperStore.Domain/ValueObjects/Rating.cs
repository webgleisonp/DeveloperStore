using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.ValueObjects;

public sealed record Rating
{
    private Rating() { }

    private Rating(decimal? rate, int? count)
    {
        Rate = rate;
        Count = count;
    }

    public decimal? Rate { get; private set; }
    public int? Count { get; private set; }

    public static Result<Rating> Create(decimal? rate, int? count) => Result.Success(new Rating(rate, count));
}