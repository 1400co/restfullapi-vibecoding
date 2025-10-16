using Core.Application.Interfaces;
using Core.Application.Services;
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
        // Register application services
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}

