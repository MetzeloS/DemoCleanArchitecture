using CleanArchDemo.Application.Abstractions.Repositories;
using CleanArchDemo.Application.Users.DTOs;
using CleanArchDemo.Domain.Entities;
using CleanArchDemo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanArchDemo.Infrastructure.Repositories;

/// <summary>
/// Provides EF Core persistence operations for users.
/// </summary>
public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    /// <summary>
    /// Initializes a new instance of the user repository.
    /// </summary>
    public UserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public async Task<(IReadOnlyCollection<User> Items, int TotalCount)> GetPagedAsync(GetUsersRequest request, CancellationToken cancellationToken)
    {
        var query = _dbContext.Users
            .AsNoTracking()
            .Include(x => x.Building)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(x =>
                x.FirstName.Contains(search) ||
                x.LastName.Contains(search) ||
                x.Email.Contains(search));
        }

        if (request.BuildingId.HasValue)
        {
            query = query.Where(x => x.BuildingId == request.BuildingId.Value);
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
    public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _dbContext.Users
            .Include(x => x.Building)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<User> AddAsync(User user, CancellationToken cancellationToken)
    {
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var created = await GetByIdAsync(user.Id, cancellationToken);
        return created ?? user;
    }

    /// <inheritdoc />
    public async Task UpdateAsync(User user, CancellationToken cancellationToken)
    {
        _dbContext.Users.Update(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(User user, CancellationToken cancellationToken)
    {
        _dbContext.Users.Remove(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> EmailExistsAsync(string email, int? excludeUserId, CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim();

        return await _dbContext.Users.AnyAsync(
            x => x.Email == normalizedEmail && (!excludeUserId.HasValue || x.Id != excludeUserId.Value),
            cancellationToken);
    }
}
