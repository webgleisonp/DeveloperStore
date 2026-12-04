using DeveloperStore.Presentation.Api.Extensions;
using DeveloperStore.Presentation.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwaggerGenWithAuthSupport(builder.Configuration);
builder.Services.AddAuthenticationAndAuthorization(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddEndpoints();

builder.Services.AddCustomLogging(builder.Configuration);
builder.Services.AddCustomVersioning();
builder.Services.AddInternalDependencies(builder.Configuration);
builder.Services.AddCustomMiddlewares();

var app = builder.Build();

app.UseCustomMiddlewares();

app.UseHttpsRedirection();

if(app.Environment.IsDevelopment())
{
    app.UseSwaggerWithAuthSupport(builder.Configuration);
}

app.UseCustomVersioning();

app.UseAuthenticationAndAuthorization();

app.Run();
