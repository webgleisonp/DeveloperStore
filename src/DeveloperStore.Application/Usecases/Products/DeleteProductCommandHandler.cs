using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Products;

public sealed class DeleteProductCommandHandler(IProductRepository productRepository, IUnityOfWork unityOfWork)
{
    public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var productExists = await productRepository.GetProductByIdAsync(request.Id, cancellationToken);

        if (productExists is null)
            return Result.Failure(DomainErrors.Product.ProductNotFound);

        await productRepository.DeleteProductAsync(productExists, cancellationToken);

        await unityOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}