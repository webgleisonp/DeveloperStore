using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;
using DeveloperStore.Domain.ValueObjects;

namespace DeveloperStore.Application.Usecases.Products;

public sealed class CreateProductCommandHandler(IProductRepository productRepository, IUnityOfWork unityOfWork)
{
    public async Task<Result<ProductResponse>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var rating = Rating.Create(request.RatingRate, request.RatingCount).Value;
        var product = Product.Create(request.Title, request.Price, request.Description, request.Category, request.Image, rating);
        if (product.IsFailure) return Result.Failure<ProductResponse>(product.Error);
        if (await productRepository.GetProductsByTitleAsync(request.Title, cancellationToken) is not null)
            return Result.Failure<ProductResponse>(DomainErrors.Product.ProductExists);

        await productRepository.CreateProductsAsync(product.Value, cancellationToken);
        await unityOfWork.SaveChangesAsync(cancellationToken);
        var value = product.Value;
        return Result.Success(new ProductResponse(value.Id, value.Title, value.Price, value.Description, value.Category, value.Image, value.Rating));
    }
}