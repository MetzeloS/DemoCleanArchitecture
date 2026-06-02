namespace CleanArchDemo.Application.Users.DTOs;

/// <summary>
/// Represents the payload to update a user.
/// </summary>
public sealed class UpdateUserRequest
{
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
}
