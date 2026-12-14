using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Domain.Entities;

public sealed class Product : AggregateRoot
{
    private Product() { }
    private Product(Guid id) : base(id) { }

    public string Title { get; private set; } = null!;
    public decimal Price { get; private set; }
    public string Description { get; private set; } = null!;
    public string Category { get; private set; } = null!;
    public string Image { get; private set; } = null!;
    public Rating Rating { get; private set; } = null!;

    public static Result<Product> Create(string? title, decimal price, string? description, string? category, string? image, Rating? rating)
    {
        var result = ValidateTitle(title); if (result.IsFailure) return Result.Failure<Product>(result.Error);
        result = ValidatePrice(price); if (result.IsFailure) return Result.Failure<Product>(result.Error);
        result = ValidateDescription(description); if (result.IsFailure) return Result.Failure<Product>(result.Error);
        result = ValidateCategory(category); if (result.IsFailure) return Result.Failure<Product>(result.Error);
        result = ValidateImage(image); if (result.IsFailure) return Result.Failure<Product>(result.Error);

        return Result.Success(new Product(Guid.NewGuid())
        {
            Title = title!, Price = price, Description = description!, Category = category!, Image = image!,
            Rating = rating ?? Rating.Create(null, null).Value
        });
    }

    public Result Update(string? title, decimal price, string? description, string? category, string? image, Rating? rating)
    {
        var result = ValidateTitle(title); if (result.IsFailure) return Result.Failure(result.Error);
        result = ValidatePrice(price); if (result.IsFailure) return Result.Failure(result.Error);
        result = ValidateDescription(description); if (result.IsFailure) return Result.Failure(result.Error);
        result = ValidateCategory(category); if (result.IsFailure) return Result.Failure(result.Error);
        result = ValidateImage(image); if (result.IsFailure) return Result.Failure(result.Error);

        Title = title!;
        Price = price;
        Description = description!;
        Category = category!;
        Image = image!;
        Rating = rating ?? Rating.Create(null, null).Value;
        return Result.Success();
    }

    public static Result ValidateTitle(string? value) => string.IsNullOrWhiteSpace(value) ? Result.Failure(DomainErrors.Product.TitleRequired) : Result.Success();
    public static Result ValidatePrice(decimal value) => value <= 0 ? Result.Failure(DomainErrors.Product.PriceInvalid) : Result.Success();
    public static Result ValidateDescription(string? value) => string.IsNullOrWhiteSpace(value) ? Result.Failure(DomainErrors.Product.DescriptionRequired) : Result.Success();
    public static Result ValidateCategory(string? value) => string.IsNullOrWhiteSpace(value) ? Result.Failure(DomainErrors.Product.CategoryRequired) : Result.Success();
    public static Result ValidateImage(string? value) => string.IsNullOrWhiteSpace(value) ? Result.Failure(DomainErrors.Product.ImageRequired) : Result.Success();
}
