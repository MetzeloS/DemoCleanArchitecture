namespace CleanArchDemo.Application.Buildings.Services;

/// <summary>
/// Represents the result of deleting a building.
/// </summary>
public sealed class DeleteBuildingResult
{
    /// <summary>
    /// Gets or sets whether the building was found.
    /// </summary>
    public bool Found { get; set; }

    /// <summary>
    /// Gets or sets whether the building has related users.
    /// </summary>
    public bool HasRelatedUsers { get; set; }
}
