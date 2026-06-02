namespace CleanArchDemo.Domain.Entities;

/// <summary>
/// Represents a building that can contain many users.
/// </summary>
public sealed class Building
{
    /// <summary>
    /// Gets or sets the unique building identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the building name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the building address.
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the building city.
    /// </summary>
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the UTC creation timestamp.
    /// </summary>
    public DateTime CreatedAtUtc { get; set; }

    /// <summary>
    /// Gets the users that belong to this building.
    /// </summary>
    public ICollection<User> Users { get; } = new List<User>();
}
