using CleanArchDemo.Application.Abstractions.Repositories;
using CleanArchDemo.Application.Buildings.DTOs;
using CleanArchDemo.Application.Common;
using CleanArchDemo.Domain.Entities;
using FluentValidation;

namespace CleanArchDemo.Application.Buildings.Services;

/// <summary>
/// Implements building application operations.
/// </summary>
public sealed class BuildingService : IBuildingService
{
    private readonly IBuildingRepository _buildingRepository;
    private readonly IValidator<CreateBuildingRequest> _createValidator;
    private readonly IValidator<UpdateBuildingRequest> _updateValidator;

    /// <summary>
    /// Initializes a new instance of the building service.
    /// </summary>
    public BuildingService(
        IBuildingRepository buildingRepository,
        IValidator<CreateBuildingRequest> createValidator,
        IValidator<UpdateBuildingRequest> updateValidator)
    {
        _buildingRepository = buildingRepository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <inheritdoc />
    public async Task<PagedResult<BuildingDto>> GetPagedAsync(GetBuildingsRequest request, CancellationToken cancellationToken)
    {
        request.Page = request.Page <= 0 ? 1 : request.Page;
        request.PageSize = request.PageSize is <= 0 or > 100 ? 10 : request.PageSize;

        var (items, totalCount) = await _buildingRepository.GetPagedAsync(request, cancellationToken);

        return new PagedResult<BuildingDto>
        {
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            Items = items.Select(MapToDto).ToArray()
        };
    }

    /// <inheritdoc />
    public async Task<BuildingDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await _buildingRepository.GetByIdAsync(id, cancellationToken);
        return entity is null ? null : MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task<BuildingDto> CreateAsync(CreateBuildingRequest request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var entity = new Building
        {
            Name = request.Name.Trim(),
            Address = request.Address.Trim(),
            City = request.City.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        var created = await _buildingRepository.AddAsync(entity, cancellationToken);
        return MapToDto(created);
    }

    /// <inheritdoc />
    public async Task<BuildingDto?> UpdateAsync(int id, UpdateBuildingRequest request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var entity = await _buildingRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        entity.Name = request.Name.Trim();
        entity.Address = request.Address.Trim();
        entity.City = request.City.Trim();

        await _buildingRepository.UpdateAsync(entity, cancellationToken);

        var updated = await _buildingRepository.GetByIdAsync(id, cancellationToken);
        return updated is null ? null : MapToDto(updated);
    }

    /// <inheritdoc />
    public async Task<DeleteBuildingResult> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await _buildingRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return new DeleteBuildingResult { Found = false };
        }

        var hasUsers = await _buildingRepository.HasUsersAsync(id, cancellationToken);
        if (hasUsers)
        {
            return new DeleteBuildingResult
            {
                Found = true,
                HasRelatedUsers = true
            };
        }

        await _buildingRepository.DeleteAsync(entity, cancellationToken);

        return new DeleteBuildingResult
        {
            Found = true,
            HasRelatedUsers = false
        };
    }

    /// <summary>
    /// Maps a building entity to DTO.
    /// </summary>
    private static BuildingDto MapToDto(Building entity)
    {
        return new BuildingDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Address = entity.Address,
            City = entity.City,
            CreatedAtUtc = entity.CreatedAtUtc
        };
    }
}
