namespace CleanArchDemo.Domain.Entities;

/// <summary>
/// Represents an application user.
/// </summary>
public sealed class User
{
    /// <summary>
    /// Gets or sets the unique user identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the user's first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's email.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the related building identifier.
    /// </summary>
    public int BuildingId { get; set; }

    /// <summary>
    /// Gets or sets the related building.
    /// </summary>
    public Building? Building { get; set; }

    /// <summary>
    /// Gets or sets the UTC creation timestamp.
    /// </summary>
    public DateTime CreatedAtUtc { get; set; }
}
