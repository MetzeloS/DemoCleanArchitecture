using CleanArchDemo.Application.Buildings.DTOs;
using CleanArchDemo.Domain.Entities;

namespace CleanArchDemo.Application.Abstractions.Repositories;

/// <summary>
/// Defines persistence operations for buildings.
/// </summary>
public interface IBuildingRepository
{
    /// <summary>
    /// Retrieves buildings using paging and filters.
    /// </summary>
    Task<(IReadOnlyCollection<Building> Items, int TotalCount)> GetPagedAsync(GetBuildingsRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Retrieves a building by identifier.
    /// </summary>
    Task<Building?> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a building to storage.
    /// </summary>
    Task<Building> AddAsync(Building building, CancellationToken cancellationToken);

    /// <summary>
    /// Updates a building in storage.
    /// </summary>
    Task UpdateAsync(Building building, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a building from storage.
    /// </summary>
    Task DeleteAsync(Building building, CancellationToken cancellationToken);

    /// <summary>
    /// Checks whether users exist for the building.
    /// </summary>
    Task<bool> HasUsersAsync(int buildingId, CancellationToken cancellationToken);
}
