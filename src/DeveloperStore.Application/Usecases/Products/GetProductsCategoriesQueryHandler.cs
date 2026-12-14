using DeveloperStore.Application.Shared;
using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace DeveloperStore.Application.Usecases.Products;

public sealed class GetProductsCategoriesQueryHandler(IApplicationDbContext applicationDbContext)
{
    public async Task<PaginatedResult<List<string>>> Handle(GetProductsCategoriesQuery request, CancellationToken cancellationToken)
    {
        if (request.Page <= 0)
            return PaginatedResult.Failure<List<string>>(ApplicationErrors.Pagination.InvalidPageNumber);

        if (request.PageSize <= 0)
            return PaginatedResult.Failure<List<string>>(ApplicationErrors.Pagination.InvalidPageSize);

        var query = applicationDbContext.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Order))
        {
            var orderParts = request.Order.Split(',');

            IOrderedQueryable<Product>? orderedResult = null;

            foreach (var part in orderParts)
            {
                var trimmedPart = part.Trim();
                var isDescending = trimmedPart.EndsWith(" desc", StringComparison.OrdinalIgnoreCase);
                var propertyName = trimmedPart
                    .Replace(" asc", "", StringComparison.OrdinalIgnoreCase)
                    .Replace(" desc", "", StringComparison.OrdinalIgnoreCase)
                    .Trim();

                if (orderedResult == null)
                {
                    orderedResult = isDescending
                        ? query.OrderByDescending(u => GetPropertyValue(u, propertyName))
                        : query.OrderBy(u => GetPropertyValue(u, propertyName));
                }
                else
                {
                    orderedResult = isDescending
                        ? orderedResult.ThenByDescending(u => GetPropertyValue(u, propertyName))
                        : orderedResult.ThenBy(u => GetPropertyValue(u, propertyName));
                }
            }

            query = orderedResult is not null ? orderedResult : query;
        }

        var totalItems = await query
            .Select(p => p.Category)
            .Distinct()
            .CountAsync(cancellationToken);

        var products = await query
            .Select(p => p.Category)
            .Distinct()
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        if (products is null || !products.Any())
            return PaginatedResult.Failure<List<string>>(DomainErrors.Product.ProductsTableIsEmpty);

        var totalPages = (int)Math.Ceiling(totalItems / (double)request.PageSize);
        if (request.Page > totalPages)
            return PaginatedResult.Failure<List<string>>(ApplicationErrors.Pagination.PageExceedsLimit(request.Page, totalPages));

        return PaginatedResult.Success(products, totalItems, request.Page, request.PageSize);
    }

    public object? GetPropertyValue(Product value, string propertyName)
    {
        return propertyName.ToLower() switch
        {
            "title" => value.Title,
            "price" => value.Price,
            "category" => value.Category,
            "image" => value.Image,
            "rate" => value.Rating.Rate,
            _ => null
        };
    }
}
