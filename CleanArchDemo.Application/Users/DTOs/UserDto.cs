namespace CleanArchDemo.Application.Users.DTOs;

/// <summary>
/// Represents user data returned by the API.
/// </summary>
public sealed class UserDto
{
    /// <summary>
    /// Gets or sets the user identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the building identifier.
    /// </summary>
    public int BuildingId { get; set; }

    /// <summary>
    /// Gets or sets the building name.
    /// </summary>
    public string BuildingName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the UTC creation timestamp.
    /// </summary>
    public DateTime CreatedAtUtc { get; set; }
}
