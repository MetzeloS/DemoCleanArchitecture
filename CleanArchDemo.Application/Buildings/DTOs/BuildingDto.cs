namespace CleanArchDemo.Application.Buildings.DTOs;

/// <summary>
/// Represents building data returned by the API.
/// </summary>
public sealed class BuildingDto
{
    /// <summary>
    /// Gets or sets the building identifier.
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
    /// Gets or sets the city.
    /// </summary>
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the UTC creation timestamp.
    /// </summary>
    public DateTime CreatedAtUtc { get; set; }
}
