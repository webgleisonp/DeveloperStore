using DeveloperStore.Application.Shared;
using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace DeveloperStore.Application.Usecases.Products;

public sealed class GetProductsByCategoryQueryHandler(IApplicationDbContext applicationDbContext)
{
    public async Task<PaginatedResult<IEnumerable<ProductResponse>>> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
    {
        if (request.Page <= 0)
            return PaginatedResult.Failure<IEnumerable<ProductResponse>>(ApplicationErrors.Pagination.InvalidPageNumber);

        if (request.PageSize <= 0)
            return PaginatedResult.Failure<IEnumerable<ProductResponse>>(ApplicationErrors.Pagination.InvalidPageSize);

        var query = applicationDbContext.Products
            .Where(p=>p.Category.Equals(request.Category, StringComparison.OrdinalIgnoreCase))
            .AsQueryable();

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

        var totalItems = await query.CountAsync(cancellationToken);

        var products = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        if (products is null || !products.Any())
            return PaginatedResult.Failure<IEnumerable<ProductResponse>>(DomainErrors.Product.ProductNotFound);

        var totalPages = (int)Math.Ceiling(totalItems / (double)request.PageSize);
        if (request.Page > totalPages)
            return PaginatedResult.Failure<IEnumerable<ProductResponse>>(ApplicationErrors.Pagination.PageExceedsLimit(request.Page, totalPages));

        return PaginatedResult.Success(products.Select(p => new ProductResponse(p.Id, p.Title, p.Price, p.Description, p.Category, p.Image, p.Rating)), totalItems, request.Page, request.PageSize);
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
