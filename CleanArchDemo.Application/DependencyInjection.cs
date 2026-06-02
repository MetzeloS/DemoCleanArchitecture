using CleanArchDemo.Application.Auth;
using CleanArchDemo.Application.Auth.Services;
using CleanArchDemo.Application.Buildings.Services;
using CleanArchDemo.Application.Users.Services;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchDemo.Application;

/// <summary>
/// Provides dependency injection registration for the application layer.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds application layer services and validators.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, includeInternalTypes: false);

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IBuildingService, BuildingService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
