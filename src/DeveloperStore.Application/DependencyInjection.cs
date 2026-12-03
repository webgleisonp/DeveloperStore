using Microsoft.Extensions.DependencyInjection;
using DeveloperStore.Application.Abstractions;

namespace DeveloperStore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var applicationAssembly = ApplicationAssembly.Get();
        foreach (var handler in applicationAssembly.DefinedTypes
                     .Where(type => type is { IsAbstract: false, IsInterface: false } && type.Name.EndsWith("Handler", StringComparison.Ordinal)))
        {
            services.AddTransient(handler.AsType());
        }

        services.AddTransient<ICommandExecutor, CommandExecutor>();
        return services;
    }
}
