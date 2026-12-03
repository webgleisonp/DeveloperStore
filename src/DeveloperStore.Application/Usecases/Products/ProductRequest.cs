namespace DeveloperStore.Application.Usecases.Products;

public sealed record ProductRequest(string Title, decimal Price, string Description, string Category, string Image, RatingRequest? Rating);