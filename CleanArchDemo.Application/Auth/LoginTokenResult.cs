namespace CleanArchDemo.Application.Auth;

/// <summary>
/// Represents generated token details.
/// </summary>
public sealed class LoginTokenResult
{
    /// <summary>
    /// Gets or sets the generated token value.
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the UTC expiration timestamp.
    /// </summary>
    public DateTime ExpiresAtUtc { get; set; }
}
