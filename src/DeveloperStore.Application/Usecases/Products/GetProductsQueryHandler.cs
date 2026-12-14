using DeveloperStore.Application.Shared;
using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace DeveloperStore.Application.Usecases.Products;

public sealed class GetProductsQueryHandler(IApplicationDbContext applicationDbContext)
{
    public async Task<PaginatedResult<IEnumerable<ProductResponse>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        if (request.Page <= 0)
            return PaginatedResult.Failure<IEnumerable<ProductResponse>>(ApplicationErrors.Pagination.InvalidPageNumber);

        if (request.PageSize <= 0)
            return PaginatedResult.Failure<IEnumerable<ProductResponse>>(ApplicationErrors.Pagination.InvalidPageSize);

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

                orderedResult = propertyName.ToLowerInvariant() switch
                {
                    "title" => orderedResult is null
                        ? (isDescending ? query.OrderByDescending(product => product.Title) : query.OrderBy(product => product.Title))
                        : (isDescending ? orderedResult.ThenByDescending(product => product.Title) : orderedResult.ThenBy(product => product.Title)),
                    "price" => orderedResult is null
                        ? (isDescending ? query.OrderByDescending(product => product.Price) : query.OrderBy(product => product.Price))
                        : (isDescending ? orderedResult.ThenByDescending(product => product.Price) : orderedResult.ThenBy(product => product.Price)),
                    "category" => orderedResult is null
                        ? (isDescending ? query.OrderByDescending(product => product.Category) : query.OrderBy(product => product.Category))
                        : (isDescending ? orderedResult.ThenByDescending(product => product.Category) : orderedResult.ThenBy(product => product.Category)),
                    "image" => orderedResult is null
                        ? (isDescending ? query.OrderByDescending(product => product.Image) : query.OrderBy(product => product.Image))
                        : (isDescending ? orderedResult.ThenByDescending(product => product.Image) : orderedResult.ThenBy(product => product.Image)),
                    _ => orderedResult
                };
            }

            query = orderedResult is not null ? orderedResult : query;
        }

        var totalItems = await query
            .CountAsync(cancellationToken);

        var products = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        if (products is null || !products.Any())
            return PaginatedResult.Failure<IEnumerable<ProductResponse>>(DomainErrors.Product.ProductsTableIsEmpty);

        var response = products.Select(p => new ProductResponse(p.Id, p.Title, p.Price, p.Description, p.Category, p.Image, p.Rating));

        return PaginatedResult.Success(response, totalItems, request.Page, request.PageSize);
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
