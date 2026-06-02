using CleanArchDemo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanArchDemo.Infrastructure.Persistence;

/// <summary>
/// Provides database initialization and seed data for demos.
/// </summary>
public static class DbInitializer
{
    /// <summary>
    /// Ensures the database is created and seeded.
    /// </summary>
    public static async Task InitializeAsync(AppDbContext dbContext, CancellationToken cancellationToken = default)
    {
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        if (await dbContext.Buildings.AnyAsync(cancellationToken))
        {
            return;
        }

        var buildings = new List<Building>
        {
            new() { Name = "North Campus", Address = "100 Main St", City = "Athens", CreatedAtUtc = DateTime.UtcNow },
            new() { Name = "West Office", Address = "200 Lake Ave", City = "Thessaloniki", CreatedAtUtc = DateTime.UtcNow }
        };

        dbContext.Buildings.AddRange(buildings);
        await dbContext.SaveChangesAsync(cancellationToken);

        var users = new List<User>
        {
            new() { FirstName = "John", LastName = "Doe", Email = "john.doe@demo.local", BuildingId = buildings[0].Id, CreatedAtUtc = DateTime.UtcNow },
            new() { FirstName = "Anna", LastName = "Smith", Email = "anna.smith@demo.local", BuildingId = buildings[1].Id, CreatedAtUtc = DateTime.UtcNow }
        };

        dbContext.Users.AddRange(users);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
