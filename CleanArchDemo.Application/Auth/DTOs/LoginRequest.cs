namespace CleanArchDemo.Application.Auth.DTOs;

/// <summary>
/// Represents login credentials.
/// </summary>
public sealed class LoginRequest
{
    /// <summary>
    /// Gets or sets the user name.
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the password.
    /// </summary>
    public string Password { get; set; } = string.Empty;
}
