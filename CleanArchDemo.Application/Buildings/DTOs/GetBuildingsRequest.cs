using CleanArchDemo.Application.Common;

namespace CleanArchDemo.Application.Buildings.DTOs;

/// <summary>
/// Represents filters for listing buildings.
/// </summary>
public sealed class GetBuildingsRequest : PaginationRequest
{
    /// <summary>
    /// Gets or sets the optional search text.
    /// </summary>
    public string? Search { get; set; }

    /// <summary>
    /// Gets or sets the optional city filter.
    /// </summary>
    public string? City { get; set; }
}
