using CleanArchDemo.Application.Abstractions.Repositories;
using CleanArchDemo.Application.Common;
using CleanArchDemo.Application.Users.DTOs;
using CleanArchDemo.Domain.Entities;
using FluentValidation;

namespace CleanArchDemo.Application.Users.Services;

/// <summary>
/// Implements user application operations.
/// </summary>
public sealed class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IBuildingRepository _buildingRepository;
    private readonly IValidator<CreateUserRequest> _createValidator;
    private readonly IValidator<UpdateUserRequest> _updateValidator;

    /// <summary>
    /// Initializes a new instance of the user service.
    /// </summary>
    public UserService(
        IUserRepository userRepository,
        IBuildingRepository buildingRepository,
        IValidator<CreateUserRequest> createValidator,
        IValidator<UpdateUserRequest> updateValidator)
    {
        _userRepository = userRepository;
        _buildingRepository = buildingRepository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <inheritdoc />
    public async Task<PagedResult<UserDto>> GetPagedAsync(GetUsersRequest request, CancellationToken cancellationToken)
    {
        request.Page = request.Page <= 0 ? 1 : request.Page;
        request.PageSize = request.PageSize is <= 0 or > 100 ? 10 : request.PageSize;

        var (items, totalCount) = await _userRepository.GetPagedAsync(request, cancellationToken);

        return new PagedResult<UserDto>
        {
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            Items = items.Select(MapToDto).ToArray()
        };
    }

    /// <inheritdoc />
    public async Task<UserDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await _userRepository.GetByIdAsync(id, cancellationToken);
        return entity is null ? null : MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var building = await _buildingRepository.GetByIdAsync(request.BuildingId, cancellationToken);
        if (building is null)
        {
            throw new InvalidOperationException("Building was not found.");
        }

        var emailExists = await _userRepository.EmailExistsAsync(request.Email, null, cancellationToken);
        if (emailExists)
        {
            throw new InvalidOperationException("Email already exists.");
        }

        var entity = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            BuildingId = request.BuildingId,
            CreatedAtUtc = DateTime.UtcNow
        };

        var created = await _userRepository.AddAsync(entity, cancellationToken);
        return MapToDto(created);
    }

    /// <inheritdoc />
    public async Task<UserDto?> UpdateAsync(int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var entity = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        var building = await _buildingRepository.GetByIdAsync(request.BuildingId, cancellationToken);
        if (building is null)
        {
            throw new InvalidOperationException("Building was not found.");
        }

        var emailExists = await _userRepository.EmailExistsAsync(request.Email, id, cancellationToken);
        if (emailExists)
        {
            throw new InvalidOperationException("Email already exists.");
        }

        entity.FirstName = request.FirstName.Trim();
        entity.LastName = request.LastName.Trim();
        entity.Email = request.Email.Trim();
        entity.BuildingId = request.BuildingId;

        await _userRepository.UpdateAsync(entity, cancellationToken);

        var updated = await _userRepository.GetByIdAsync(id, cancellationToken);
        return updated is null ? null : MapToDto(updated);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        await _userRepository.DeleteAsync(entity, cancellationToken);
        return true;
    }

    /// <summary>
    /// Maps a user entity to DTO.
    /// </summary>
    private static UserDto MapToDto(User entity)
    {
        return new UserDto
        {
            Id = entity.Id,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            Email = entity.Email,
            BuildingId = entity.BuildingId,
            BuildingName = entity.Building?.Name ?? string.Empty,
            CreatedAtUtc = entity.CreatedAtUtc
        };
    }
}
