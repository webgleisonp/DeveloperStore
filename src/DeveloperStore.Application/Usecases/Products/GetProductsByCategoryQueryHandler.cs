using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Products;

public sealed class GetProductsByCategoryQueryHandler(IProductRepository productRepository)
{
    public async Task<PaginatedResult<IEnumerable<ProductResponse>>> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
    {
        var products = await productRepository.GetProductsByCategoryAsync(request.Category, cancellationToken);

        if (products is null || !products.Any())
            return PaginatedResult.Failure<IEnumerable<ProductResponse>>(DomainErrors.Product.ProductNotFound);

        var productList = products.ToList();
        var totalItems = productList.Count;
        var currentPage = request.Page ?? 1;
        var pageSize = request.PageSize ?? totalItems;

        if (currentPage <= 0)
            return PaginatedResult.Failure<IEnumerable<ProductResponse>>(DomainErrors.Pagination.InvalidPage);

        if (pageSize <= 0)
            return PaginatedResult.Failure<IEnumerable<ProductResponse>>(DomainErrors.Pagination.InvalidPageSize);

        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
        if (currentPage > totalPages)
            return PaginatedResult.Failure<IEnumerable<ProductResponse>>(DomainErrors.Pagination.PageExceedsLimit(currentPage, totalPages));

        IEnumerable<ProductResponse> response = productList
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductResponse(p.Id, p.Title, p.Price, p.Description, p.Category, p.Image, p.Rating))
            .ToArray();

        return PaginatedResult.Success(response, totalItems, currentPage, pageSize);
    }
}
