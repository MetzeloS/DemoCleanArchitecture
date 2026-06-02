namespace CleanArchDemo.Application.Buildings.DTOs;

/// <summary>
/// Represents the payload to create a building.
/// </summary>
public sealed class CreateBuildingRequest
{
    /// <summary>
    /// Gets or sets the building name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the address.
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the city.
    /// </summary>
    public string City { get; set; } = string.Empty;
}
