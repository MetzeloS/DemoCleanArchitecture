using CleanArchDemo.Application.Common;

namespace CleanArchDemo.Application.Users.DTOs;

/// <summary>
/// Represents filters for listing users.
/// </summary>
public sealed class GetUsersRequest : PaginationRequest
{
    /// <summary>
    /// Gets or sets the optional search text.
    /// </summary>
    public string? Search { get; set; }

    /// <summary>
    /// Gets or sets the optional building identifier filter.
    /// </summary>
    public int? BuildingId { get; set; }
}
