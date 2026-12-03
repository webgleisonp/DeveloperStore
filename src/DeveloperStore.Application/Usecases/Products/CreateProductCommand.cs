namespace DeveloperStore.Application.Usecases.Products;

public sealed record CreateProductCommand(string Title, decimal Price, string Description, string Category, string Image, decimal? RatingRate, int? RatingCount);