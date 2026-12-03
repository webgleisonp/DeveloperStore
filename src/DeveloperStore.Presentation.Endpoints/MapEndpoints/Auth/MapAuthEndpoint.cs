using DeveloperStore.Application.Abstractions;
using DeveloperStore.Application.Usecases.Authentication;
using DeveloperStore.Domain.Shared;
using DeveloperStore.Presentation.Endpoints.Abstractions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using System.Text.Json.Serialization;

namespace DeveloperStore.Presentation.Endpoints.MapEndpoints.Auth;

internal sealed class MapAuthEndpoint : IEndpointMap
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPost("auth", AuthenticateUserAsync)
            .AllowAnonymous()
            .Produces<Result<AuthResponse>>()
            .Produces(404)
            .Produces<Result<AuthResponse>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithTags("Auth")
            .MapToApiVersion(1);

        app.MapPost("auth/token", CreateOAuthTokenAsync)
            .AllowAnonymous()
            .Accepts<IFormCollection>("application/x-www-form-urlencoded")
            .Produces<OAuthTokenResponse>()
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .WithTags("Auth")
            .MapToApiVersion(1);
    }

    public async Task<IResult> AuthenticateUserAsync(ICommandExecutor executor, AuthCommandHandler handler,
        [FromBody] AuthRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AuthCommand(request.UserName, request.Password);

        var result = await executor.ExecuteAsync(command, handler.Handle, cancellationToken);

        if (result.IsFailure && result.Error.Code == "404")
            return Results.NotFound(result);

        if (result.IsSuccess)
            return Results.Ok(result);

        return Results.BadRequest(result);
    }

    public async Task<IResult> CreateOAuthTokenAsync(ICommandExecutor executor, AuthCommandHandler handler,
        HttpRequest httpRequest,
        CancellationToken cancellationToken)
    {
        if (!httpRequest.HasFormContentType)
            return Results.BadRequest(new { error = "invalid_request" });

        var form = await httpRequest.ReadFormAsync(cancellationToken);
        if (!string.Equals(form["grant_type"], "password", StringComparison.Ordinal))
            return Results.BadRequest(new { error = "unsupported_grant_type" });

        var command = new AuthCommand(form["username"].ToString(), form["password"].ToString());
        var result = await executor.ExecuteAsync(command, handler.Handle, cancellationToken);

        if (result.IsFailure)
            return Results.Unauthorized();

        return Results.Ok(new OAuthTokenResponse(result.Value.Token, "Bearer", 3600));
    }
}

public sealed record OAuthTokenResponse(
    [property: JsonPropertyName("access_token")] string AccessToken,
    [property: JsonPropertyName("token_type")] string TokenType,
    [property: JsonPropertyName("expires_in")] int ExpiresIn);
