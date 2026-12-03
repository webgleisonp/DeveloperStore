namespace DeveloperStore.Application.Usecases.Products;

public sealed record RatingRequest(decimal? Rate, int? Count);