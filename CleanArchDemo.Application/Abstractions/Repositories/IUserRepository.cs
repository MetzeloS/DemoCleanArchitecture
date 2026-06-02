using CleanArchDemo.Application.Users.DTOs;
using CleanArchDemo.Domain.Entities;

namespace CleanArchDemo.Application.Abstractions.Repositories;

/// <summary>
/// Defines persistence operations for users.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Retrieves users using paging and filters.
    /// </summary>
    Task<(IReadOnlyCollection<User> Items, int TotalCount)> GetPagedAsync(GetUsersRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Retrieves a user by identifier.
    /// </summary>
    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a user to storage.
    /// </summary>
    Task<User> AddAsync(User user, CancellationToken cancellationToken);

    /// <summary>
    /// Updates a user in storage.
    /// </summary>
    Task UpdateAsync(User user, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a user from storage.
    /// </summary>
    Task DeleteAsync(User user, CancellationToken cancellationToken);

    /// <summary>
    /// Checks whether the email already exists.
    /// </summary>
    Task<bool> EmailExistsAsync(string email, int? excludeUserId, CancellationToken cancellationToken);
}
