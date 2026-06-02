using CleanArchDemo.Application.Auth.DTOs;

namespace CleanArchDemo.Application.Auth.Services;

/// <summary>
/// Defines authentication operations.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Tries to authenticate a user and return token data.
    /// </summary>
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
}
