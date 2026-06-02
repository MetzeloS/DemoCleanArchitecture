namespace CleanArchDemo.Application.Auth;

/// <summary>
/// Represents JWT authentication configuration.
/// </summary>
public sealed class JwtOptions
{
    /// <summary>
    /// Gets or sets the issuer value.
    /// </summary>
    public string Issuer { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the audience value.
    /// </summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the signing key.
    /// </summary>
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the token expiration in minutes.
    /// </summary>
    public int ExpirationMinutes { get; set; } = 60;

    /// <summary>
    /// Gets or sets the demo user name.
    /// </summary>
    public string DemoUserName { get; set; } = "demo";

    /// <summary>
    /// Gets or sets the demo password.
    /// </summary>
    public string DemoPassword { get; set; } = "demo123!";
}
