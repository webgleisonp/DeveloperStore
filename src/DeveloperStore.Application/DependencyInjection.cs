using DeveloperStore.Application.Usecases.Carts;
using DeveloperStore.Application.Usecases.Products;
using Microsoft.Extensions.DependencyInjection;

namespace DeveloperStore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AddItemToCartCommandHandler>();
        services.AddScoped<CreateCartCommandHandler>(); 
        services.AddScoped<DeleteCartCommandHandler>();
        services.AddScoped<DeleteCartItemCommandHandler>();
        services.AddScoped<GetCartByIdQueryHandler>();
        services.AddScoped<GetCartsQueryHandler>();

        services.AddScoped<CreateProductCommandHandler>();
        services.AddScoped<DeleteProductCommandHandler>();
        services.AddScoped<GetProductByIdQueryHandler>();
        services.AddScoped<GetProductsByCategoryQueryHandler>();
        services.AddScoped<GetProductsCategoriesQueryHandler>();
        services.AddScoped<GetProductsQueryHandler>();
        services.AddScoped<UpdateProductCommandHandler>();

        return services;
    }
}
