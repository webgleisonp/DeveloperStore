using DeveloperStore.Application.Shared;
using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace DeveloperStore.Application.Usecases.Carts;

public sealed class GetCartsQueryHandler(IApplicationDbContext applicationDbContext)
{
    public async Task<PaginatedResult<IEnumerable<CartsResponse>>> Handle(GetCartsQuery request, CancellationToken cancellationToken)
    {
        if (request.Page <= 0)
            return PaginatedResult.Failure<IEnumerable<CartsResponse>>(ApplicationErrors.Pagination.InvalidPageNumber);

        if (request.PageSize <= 0)
            return PaginatedResult.Failure<IEnumerable<CartsResponse>>(ApplicationErrors.Pagination.InvalidPageSize);

        var query = applicationDbContext.Carts
            .Include(ci => ci.CartItems)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Order))
        {
            var orderParts = request.Order.Split(',');

            IOrderedQueryable<Cart>? orderedResult = null;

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

        var carts = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        if (carts is null || !carts.Any())
            return PaginatedResult.Failure<IEnumerable<CartsResponse>>(DomainErrors.Cart.CartsTableIsEmpty);

        var currentPage = request.Page;
        var pageSize = request.PageSize;
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        if (request.Page > totalPages)
            return PaginatedResult.Failure<IEnumerable<CartsResponse>>(ApplicationErrors.Pagination.PageExceedsLimit(request.Page, totalPages));

        var cartItemsResponse = carts.SelectMany(c => c.CartItems.Select(ci => new CartItemsResponse(ci.CartId, ci.ProductId, ci.Quantity, ci.Price)));
        var cartsResponse = carts.Select(c => new CartsResponse(c.Id, c.CustomerId, c.CreateDate, cartItemsResponse.Where(ci => ci.CartId == c.Id)));

        return PaginatedResult.Success(cartsResponse, totalItems, currentPage, pageSize);
    }

    public object? GetPropertyValue(Cart value, string propertyName)
    {
        return propertyName.ToLower() switch
        {
            "id" => value.Id,
            "customerId" => value.CustomerId,
            "createDate" => value.CreateDate,
            _ => null
        };
    }
}
