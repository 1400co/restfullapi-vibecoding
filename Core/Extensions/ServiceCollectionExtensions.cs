using Microsoft.Extensions.DependencyInjection;

namespace Core.Extensions;

/// <summary>
/// Extension methods for registering Core services
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers Application layer services
    /// </summary>
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        // TODO: Register application services here
        // services.AddScoped<IUserService, UserService>();

        return services;
    }
}

