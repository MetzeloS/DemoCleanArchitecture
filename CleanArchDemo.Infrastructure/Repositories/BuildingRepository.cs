using CleanArchDemo.Application.Abstractions.Repositories;
using CleanArchDemo.Application.Buildings.DTOs;
using CleanArchDemo.Domain.Entities;
using CleanArchDemo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanArchDemo.Infrastructure.Repositories;

/// <summary>
/// Provides EF Core persistence operations for buildings.
/// </summary>
public sealed class BuildingRepository : IBuildingRepository
{
    private readonly AppDbContext _dbContext;

    /// <summary>
    /// Initializes a new instance of the building repository.
    /// </summary>
    public BuildingRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public async Task<(IReadOnlyCollection<Building> Items, int TotalCount)> GetPagedAsync(GetBuildingsRequest request, CancellationToken cancellationToken)
    {
        var query = _dbContext.Buildings
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(x => x.Name.Contains(search) || x.Address.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(request.City))
        {
            var city = request.City.Trim();
            query = query.Where(x => x.City == city);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Id)
            .Skip(request.Skip)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    /// <inheritdoc />
    public async Task<Building?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _dbContext.Buildings.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Building> AddAsync(Building building, CancellationToken cancellationToken)
    {
        _dbContext.Buildings.Add(building);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return building;
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Building building, CancellationToken cancellationToken)
    {
        _dbContext.Buildings.Update(building);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Building building, CancellationToken cancellationToken)
    {
        _dbContext.Buildings.Remove(building);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> HasUsersAsync(int buildingId, CancellationToken cancellationToken)
    {
        return await _dbContext.Users.AnyAsync(x => x.BuildingId == buildingId, cancellationToken);
    }
}
