using DeveloperStore.Application.Abstractions;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Application.Usecases.Products;

public sealed class UpdateProductCommandHandler(IProductRepository productRepository, IUnityOfWork unityOfWork)
{
    public async Task<Result<ProductResponse>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var rating = Rating.Create(request.RatingRate, request.RatingCount).Value;
        var candidate = Product.Create(request.Title, request.Price, request.Description, request.Category, request.Image, rating);
        if (candidate.IsFailure) return Result.Failure<ProductResponse>(candidate.Error);
        var product = await productRepository.GetProductByIdAsync(request.Id, cancellationToken);
        if (product is null) return Result.Failure<ProductResponse>(DomainErrors.Product.ProductNotFound);

        product.SetTitle(candidate.Value.Title);
        product.SetPrice(candidate.Value.Price);
        product.SetDescription(candidate.Value.Description);
        product.SetCategory(candidate.Value.Category);
        product.SetImage(candidate.Value.Image);
        product.SetRating(candidate.Value.Rating);

        await productRepository.UpdateProductAsync(product, cancellationToken);
        await unityOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(new ProductResponse(product.Id, product.Title, product.Price, product.Description, product.Category, product.Image, product.Rating));
    }
}