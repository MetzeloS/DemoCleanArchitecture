namespace CleanArchDemo.Application.Auth;

/// <summary>
/// Provides JWT token creation operations.
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// Creates a JWT token for the provided user name.
    /// </summary>
    LoginTokenResult CreateToken(string userName);
}
