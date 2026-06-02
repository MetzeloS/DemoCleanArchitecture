using CleanArchDemo.Application.Buildings.DTOs;
using CleanArchDemo.Application.Common;

namespace CleanArchDemo.Application.Buildings.Services;

/// <summary>
/// Defines building application operations.
/// </summary>
public interface IBuildingService
{
    /// <summary>
    /// Retrieves buildings using paging and filters.
    /// </summary>
    Task<PagedResult<BuildingDto>> GetPagedAsync(GetBuildingsRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Retrieves a building by identifier.
    /// </summary>
    Task<BuildingDto?> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a new building.
    /// </summary>
    Task<BuildingDto> CreateAsync(CreateBuildingRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Updates an existing building.
    /// </summary>
    Task<BuildingDto?> UpdateAsync(int id, UpdateBuildingRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a building by identifier.
    /// </summary>
    Task<DeleteBuildingResult> DeleteAsync(int id, CancellationToken cancellationToken);
}
