using CleanArchDemo.Api.Extensions;
using CleanArchDemo.Application;
using CleanArchDemo.Infrastructure;
using CleanArchDemo.Infrastructure.Persistence;

/// <summary>
/// Bootstraps the web application.
/// </summary>
public partial class Program
{
    /// <summary>
    /// Configures and runs the API host.
    /// </summary>
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddApplication(builder.Configuration);
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddPresentation(builder.Configuration);

        var app = builder.Build();

        await InitializeDatabaseAsync(app.Services);

        app.UsePresentation();

        await app.RunAsync();
    }

    /// <summary>
    /// Initializes the SQLite database and seed data.
    /// </summary>
    private static async Task InitializeDatabaseAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await DbInitializer.InitializeAsync(dbContext);
    }
}
