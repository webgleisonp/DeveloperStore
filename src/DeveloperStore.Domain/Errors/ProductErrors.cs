using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Errors;

public static class ProductErrors
{
    public static Error TitleRequired => new("400", "Title is required.");
    public static Error PriceInvalid => new("400", "Price must be greater than zero.");
    public static Error DescriptionRequired => new("400", "Description is required.");
    public static Error CategoryRequired => new("400", "Category is required.");
    public static Error ImageRequired => new("400", "Image is required.");
}
