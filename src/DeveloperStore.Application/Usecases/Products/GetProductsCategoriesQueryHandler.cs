using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Usecases.Products;

public sealed class GetProductsCategoriesQueryHandler(IProductRepository productRepository)
{
    public async Task<PaginatedResult<IEnumerable<string>>> Handle(GetProductsCategoriesQuery request, CancellationToken cancellationToken)
    {
        var products = await productRepository.GetProductsAsync(cancellationToken);

        if (products is null || !products.Any())
            return PaginatedResult.Failure<IEnumerable<string>>(DomainErrors.Product.ProductsTableIsEmpty);

        var result = products.Select(p => p.Category).Distinct().ToList();
        var totalItems = result.Count;
        var currentPage = request.Page ?? 1;
        var pageSize = request.PageSize ?? totalItems;

        if (currentPage <= 0)
            return PaginatedResult.Failure<IEnumerable<string>>(DomainErrors.Pagination.InvalidPage);

        if (pageSize <= 0)
            return PaginatedResult.Failure<IEnumerable<string>>(DomainErrors.Pagination.InvalidPageSize);

        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
        if (currentPage > totalPages)
            return PaginatedResult.Failure<IEnumerable<string>>(DomainErrors.Pagination.PageExceedsLimit(currentPage, totalPages));

        IEnumerable<string> pagedResult = result
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .ToArray();

        return PaginatedResult.Success(pagedResult, totalItems, currentPage, pageSize);
    }
}
