using DeveloperStore.Application.Abstractions;
using DeveloperStore.Application.Usecases.Products;
using DeveloperStore.Domain.Shared;
using DeveloperStore.Presentation.Endpoints.Abstractions;
using DeveloperStore.Presentation.Endpoints.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace DeveloperStore.Presentation.Endpoints.MapEndpoints.Products;

internal sealed class MapProductsEndpoint : IEndpointMap
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("products", GetProductsAsync)
            .Produces<PaginatedResult<IEnumerable<ProductResponse>>>()
            .Produces(404)
            .Produces<PaginatedResult<IEnumerable<ProductResponse>>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithTags("Products")
            .MapToApiVersion(1);

        app.MapGet("products/{id}", GetProductByIdAsync)
            .Produces<Result<ProductResponse>>()
            .Produces(404)
            .Produces<Result<ProductResponse>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithTags("Products")
            .MapToApiVersion(1);

        app.MapPost("products", CreateProductsAsync)
            .Produces<Result<ProductResponse>>(StatusCodes.Status201Created)
            .Produces<Result<ProductResponse>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
            .RequireAuthorization()
            .WithTags("Products")
            .MapToApiVersion(1);

        app.MapPut("products/{id}", UpdateProductAsync)
            .Produces<Result<ProductResponse>>()
            .Produces(404)
            .Produces<Result<ProductResponse>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
            .RequireAuthorization()
            .WithTags("Products")
            .MapToApiVersion(1);

        app.MapDelete("products/{id}", DeleteProductAsync)
            .Produces<Result<ProductResponse>>()
            .Produces(404)
            .Produces<Result<ProductResponse>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
            .RequireAuthorization()
            .WithTags("Products")
            .MapToApiVersion(1);

        app.MapGet("products/categories", GetProductsCategoriesAsync)
            .Produces<PaginatedResult<IEnumerable<string>>>()
            .Produces(404)
            .Produces<PaginatedResult<IEnumerable<string>>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithTags("Products")
            .MapToApiVersion(1);

        app.MapGet("products/category/{category}", GetProductsByCategoryAsync)
            .Produces<PaginatedResult<IEnumerable<ProductResponse>>>()
            .Produces(404)
            .Produces<PaginatedResult<IEnumerable<ProductResponse>>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithTags("Products")
            .MapToApiVersion(1);
    }

    public async Task<IResult> GetProductsAsync(GetProductsQueryHandler handler,
        [AsParameters] PaginationRequestDto pagination,
        [FromQuery] string? order,
        CancellationToken cancellationToken)
    {
        var query = new GetProductsQuery(pagination.Page, pagination.PageSize, order);
        var result = await handler.Handle(query, cancellationToken);

        if (result.IsFailure && result.Error.Code == "404")
            return Results.NotFound(result);

        if (result.IsSuccess)
            return Results.Ok(result);

        return Results.BadRequest(result);
    }

    public async Task<IResult> GetProductByIdAsync(GetProductByIdQueryHandler handler,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetProductByIdQuery(id);
        var result = await handler.Handle(query, cancellationToken);

        if (result.IsFailure && result.Error.Code == "404")
            return Results.NotFound(result);

        if (result.IsSuccess)
            return Results.Ok(result);

        return Results.BadRequest(result);
    }

    public async Task<IResult> CreateProductsAsync(ICommandExecutor executor, CreateProductCommandHandler handler,
        [FromBody] ProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(
            request.Title,
            request.Price,
            request.Description,
            request.Category,
            request.Image,
            request.Rating?.Rate,
            request.Rating?.Count);

        var result = await executor.ExecuteAsync(command, handler.Handle, cancellationToken);

        if (result.IsFailure && result.Error.Code == "404")
            return Results.NotFound(result);

        if (result.IsSuccess)
            return Results.Created("/products", result);

        return Results.BadRequest(result);
    }

    public async Task<IResult> UpdateProductAsync(ICommandExecutor executor, UpdateProductCommandHandler handler,
        [FromRoute] Guid id,
        [FromBody] ProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProductCommand(
            id,
            request.Title,
            request.Price,
            request.Description,
            request.Category,
            request.Image,
            request.Rating?.Rate,
            request.Rating?.Count);

        var result = await executor.ExecuteAsync(command, handler.Handle, cancellationToken);

        if (result.IsFailure && result.Error.Code == "404")
            return Results.NotFound(result);

        if (result.IsSuccess)
            return Results.Ok(result);

        return Results.BadRequest(result);
    }

    public async Task<IResult> DeleteProductAsync(ICommandExecutor executor, DeleteProductCommandHandler handler,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteProductCommand(id);

        var result = await executor.ExecuteAsync(command, handler.Handle, cancellationToken);

        if (result.IsFailure && result.Error.Code == "404")
            return Results.NotFound(result);

        if (result.IsSuccess)
            return Results.Ok(result);

        return Results.BadRequest(result);
    }

    public async Task<IResult> GetProductsCategoriesAsync(
        GetProductsCategoriesQueryHandler handler,
        [AsParameters] PaginationRequestDto pagination,
        CancellationToken cancellationToken)
    {
        var query = new GetProductsCategoriesQuery(pagination.Page, pagination.PageSize);

        var result = await handler.Handle(query, cancellationToken);

        if (result.IsFailure && result.Error.Code == "404")
            return Results.NotFound(result);

        if (result.IsSuccess)
            return Results.Ok(result);

        return Results.BadRequest(result);
    }

    public async Task<IResult> GetProductsByCategoryAsync(
        GetProductsByCategoryQueryHandler handler,
        [FromRoute] string category,
        [AsParameters] PaginationRequestDto pagination,
        CancellationToken cancellationToken)
    {
        var query = new GetProductsByCategoryQuery(category, pagination.Page, pagination.PageSize);

        var result = await handler.Handle(query, cancellationToken);

        if (result.IsFailure && result.Error.Code == "404")
            return Results.NotFound(result);

        if (result.IsSuccess)
            return Results.Ok(result);

        return Results.BadRequest(result);
    }
}
