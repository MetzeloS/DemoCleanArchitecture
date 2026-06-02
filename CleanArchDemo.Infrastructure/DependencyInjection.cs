using CleanArchDemo.Application.Abstractions.Repositories;
using CleanArchDemo.Application.Auth;
using CleanArchDemo.Infrastructure.Auth;
using CleanArchDemo.Infrastructure.Persistence;
using CleanArchDemo.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchDemo.Infrastructure;

/// <summary>
/// Provides dependency injection registration for the infrastructure layer.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds infrastructure services including persistence and repositories.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=clean-arch-demo.db";

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IBuildingRepository, BuildingRepository>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        return services;
    }
}
