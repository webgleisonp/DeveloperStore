using DeveloperStore.Application.Shared.Abstractions;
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
        var product = await productRepository.GetProductByIdAsync(request.Id, cancellationToken);
        if (product is null)
            return Result.Failure<ProductResponse>(DomainErrors.Product.ProductNotFound);

        var rating = Rating.Create(request.RatingRate, request.RatingCount).Value;
        var updateResult = product.Update(request.Title, request.Price, request.Description, request.Category, request.Image, rating);
        if (updateResult.IsFailure)
            return Result.Failure<ProductResponse>(updateResult.Error);
        
        await productRepository.UpdateProductAsync(product, cancellationToken);
        
        await unityOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success(new ProductResponse(
            product.Id,
            product.Title,
            product.Price,
            product.Description,
            product.Category,
            product.Image,
            product.Rating));
    }
}