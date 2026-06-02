using CleanArchDemo.Application.Common;
using CleanArchDemo.Application.Users.DTOs;

namespace CleanArchDemo.Application.Users.Services;

/// <summary>
/// Defines user application operations.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Retrieves users using paging and filters.
    /// </summary>
    Task<PagedResult<UserDto>> GetPagedAsync(GetUsersRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Retrieves a user by identifier.
    /// </summary>
    Task<UserDto?> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a new user.
    /// </summary>
    Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Updates an existing user.
    /// </summary>
    Task<UserDto?> UpdateAsync(int id, UpdateUserRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a user by identifier.
    /// </summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
