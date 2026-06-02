namespace CleanArchDemo.Application.Auth.DTOs;

/// <summary>
/// Represents a login response with JWT token.
/// </summary>
public sealed class LoginResponse
{
    /// <summary>
    /// Gets or sets the access token.
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the token expiration in UTC.
    /// </summary>
    public DateTime ExpiresAtUtc { get; set; }
}
