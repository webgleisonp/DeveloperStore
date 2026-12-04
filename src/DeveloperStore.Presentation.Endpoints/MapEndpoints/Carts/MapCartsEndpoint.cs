using DeveloperStore.Application.Abstractions;
using DeveloperStore.Application.Usecases.Carts;
using DeveloperStore.Domain.Shared;
using DeveloperStore.Presentation.Endpoints.Abstractions;
using DeveloperStore.Presentation.Endpoints.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace DeveloperStore.Presentation.Endpoints.MapEndpoints.Carts;

internal sealed class MapCartsEndpoint : IEndpointMap
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("carts", GetCartsAsync)
            .Produces<PaginatedResult<IEnumerable<CartsResponse>>>()
            .Produces(404)
            .Produces<PaginatedResult<IEnumerable<CartsResponse>>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithTags("Carts")
            .RequireAuthorization()
            .MapToApiVersion(1);

        app.MapGet("carts/{id}", GetCartByIdAsync)
            .Produces<PaginatedResult<IEnumerable<CartsResponse>>>()
            .Produces(404)
            .Produces<PaginatedResult<IEnumerable<CartsResponse>>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithTags("Carts")
            .RequireAuthorization()
            .MapToApiVersion(1);

        app.MapPost("carts", CreateCartAsync)
            .Produces<Result<IEnumerable<CartsResponse>>>(StatusCodes.Status201Created)
            .Produces<Result<IEnumerable<CartsResponse>>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithTags("Carts")
            .RequireAuthorization()
            .MapToApiVersion(1);

        app.MapPut("carts/{id}/cart-items", AddItemToCartAsync)
            .Produces<PaginatedResult<IEnumerable<CartsResponse>>>()
            .Produces(404)
            .Produces<PaginatedResult<IEnumerable<CartsResponse>>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithTags("Carts")
            .RequireAuthorization()
            .MapToApiVersion(1);

        app.MapDelete("carts/{id}", DeleteCartAsync)
            .Produces<PaginatedResult<IEnumerable<CartsResponse>>>()
            .Produces(404)
            .Produces<PaginatedResult<IEnumerable<CartsResponse>>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithTags("Carts")
            .RequireAuthorization()
            .MapToApiVersion(1);

        app.MapDelete("carts/{id}/cart-items/{itemId}", DeleteCartItemAsync)
            .Produces<PaginatedResult<IEnumerable<CartsResponse>>>()
            .Produces(404)
            .Produces<PaginatedResult<IEnumerable<CartsResponse>>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithTags("Carts")
            .RequireAuthorization()
            .MapToApiVersion(1);
    }

    public async Task<IResult> GetCartsAsync(GetCartsQueryHandler handler,
        [AsParameters] PaginationRequestDto pagination,
        [FromQuery] string? order,
        CancellationToken cancellationToken)
    {
        var query = new GetCartsQuery(pagination.Page, pagination.PageSize, order);
        var result = await handler.Handle(query, cancellationToken);

        if (result.IsFailure && result.Error.Code == "404")
            return Results.NotFound(result);

        if (result.IsSuccess)
            return Results.Ok(result);

        return Results.BadRequest(result);
    }

    public async Task<IResult> GetCartByIdAsync(GetCartByIdQueryHandler handler,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetCartByIdQuery(id);
        var result = await handler.Handle(query, cancellationToken);

        if (result.IsFailure && result.Error.Code == "404")
            return Results.NotFound(result);

        if (result.IsSuccess)
            return Results.Ok(result);

        return Results.BadRequest(result);
    }

    public async Task<IResult> CreateCartAsync(ICommandExecutor executor, CreateCartCommandHandler handler,
        [FromBody] CartsRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateCartCommand(request.UserId, request.CreateDate, request.CartItems);
        var result = await executor.ExecuteAsync(command, handler.Handle, cancellationToken);

        if (result.IsSuccess)
            return Results.Ok(result);

        return Results.BadRequest(result);
    }

    public async Task<IResult> AddItemToCartAsync(ICommandExecutor executor, AddItemToCartCommandHandler handler,
        [FromRoute] Guid id,
        [FromBody] CartItemsRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AddItemToCartCommand(id, request.ProductId, request.Quantity, request.ItemPrice);
        var result = await executor.ExecuteAsync(command, handler.Handle, cancellationToken);

        if (result.IsFailure && result.Error.Code == "404")
            return Results.NotFound(result);

        if (result.IsSuccess)
            return Results.Ok(result);

        return Results.BadRequest(result);
    }

    public async Task<IResult> DeleteCartAsync(ICommandExecutor executor, DeleteCartCommandHandler handler,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteCartCommand(id);
        var result = await executor.ExecuteAsync(command, handler.Handle, cancellationToken);

        if (result.IsFailure && result.Error.Code == "404")
            return Results.NotFound(result);

        if (result.IsSuccess)
            return Results.Ok(result);

        return Results.BadRequest(result);
    }

    public async Task<IResult> DeleteCartItemAsync(ICommandExecutor executor, DeleteCartItemCommandHandler handler,
        [FromRoute] Guid id,
        [FromRoute] Guid itemId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteCartItemCommand(id, itemId);
        var result = await executor.ExecuteAsync(command, handler.Handle, cancellationToken);

        if (result.IsFailure && result.Error.Code == "404")
            return Results.NotFound(result);

        if (result.IsSuccess)
            return Results.Ok(result);

        return Results.BadRequest(result);
    }
}
