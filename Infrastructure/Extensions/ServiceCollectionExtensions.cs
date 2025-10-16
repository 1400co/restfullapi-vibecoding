using Core.Application.Interfaces;
using Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions;

/// <summary>
/// Extension methods for registering Infrastructure services
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers Infrastructure layer services
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Register JWT service
        services.AddScoped<IJwtService, JwtService>();

        // TODO: Register DbContext here
        // services.AddDbContext<AppDbContext>(options => ...);

        // TODO: Register repositories here
        // services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}

