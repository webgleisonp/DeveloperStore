using Asp.Versioning;
using Serilog;
using DeveloperStore.Application;
using DeveloperStore.Infra.Data;
using DeveloperStore.Presentation.Api.Middlewares;
using DeveloperStore.Presentation.Endpoints;
using Microsoft.OpenApi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace DeveloperStore.Presentation.Api.Extensions;

internal static class ConfigurationsExtensions
{
    #region Configuration services
    internal static IServiceCollection AddSwaggerGenWithAuthSupport(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSwaggerGen(options =>
        {
            options.CustomSchemaIds(id => id.FullName!.Replace("+", "."));

            options.AddSecurityDefinition("keycloak", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri(configuration["Keycloak:AuthorizationUrl"]!),
                        TokenUrl = new Uri(configuration["Keycloak:TokenUrl"]!),
                        Scopes = new Dictionary<string, string>
                        {
                            { "openid", "openid"},
                            { "profile", "profile"}
                        }
                    }
                }
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                { new OpenApiSecuritySchemeReference("keycloak", document),[]}
            });
        });

        return services;
    }

    internal static IServiceCollection AddAuthenticationAndAuthorization(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthorization();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.Audience = configuration["Authentication:Audience"];
                options.MetadataAddress = configuration["Authentication:MetadataAddress"]!;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = configuration["Authentication:ValidIssuer"],
                };
            });
        return services;
    }

    internal static IServiceCollection AddCustomLogging(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSerilog((services, loggerConfiguration) =>
        loggerConfiguration
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(services));

        return services;
    }

    internal static IServiceCollection AddCustomVersioning(this IServiceCollection services)
    {
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1);
            options.ApiVersionReader = new UrlSegmentApiVersionReader();
        }).AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'V";
            options.SubstituteApiVersionInUrl = true;
        });

        return services;
    }

    internal static IServiceCollection AddInternalDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddApplication();
        services.AddInfrastructureData(configuration);
        services.AddProblemDetails();

        return services;
    }

    internal static IServiceCollection AddCustomMiddlewares(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        return services;
    }
    #endregion

    #region Configuration middlewares
    internal static WebApplication UseCustomMiddlewares(this WebApplication app)
    {
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseSerilogRequestLogging();
        app.UseExceptionHandler();

        return app;
    }

    internal static WebApplication UseCustomVersioning(this WebApplication app)
    {
        var apiVersionSet = app.NewApiVersionSet()
                        .HasApiVersion(new ApiVersion(1))
                        .HasApiVersion(new ApiVersion(2))
                        .ReportApiVersions()
                        .Build();
        RouteGroupBuilder group = app.MapGroup("api/v{version:apiVersion}")
            .WithApiVersionSet(apiVersionSet);

        app.MapEndpoints(group);

        return app;
    }

    internal static WebApplication UseAuthenticationAndAuthorization(this WebApplication app)
    {
        app.UseAuthentication();
        app.UseAuthorization();
        return app;
    }

    internal static WebApplication UseSwaggerWithAuthSupport(this WebApplication app, IConfiguration configuration)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.OAuthClientId(configuration["Keycloak:ClientId"]!);
            options.OAuthScopes("openid", "profile");

            var keycloakClientSecret = configuration["Keycloak:ClientSecret"];
            if (!string.IsNullOrWhiteSpace(keycloakClientSecret))
                options.OAuthClientSecret(keycloakClientSecret);
        });

        return app;
    }
    #endregion
}
