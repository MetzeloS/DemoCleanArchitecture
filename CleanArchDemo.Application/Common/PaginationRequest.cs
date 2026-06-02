namespace CleanArchDemo.Application.Common;

/// <summary>
/// Represents pagination parameters.
/// </summary>
public class PaginationRequest
{
    /// <summary>
    /// Gets or sets the requested page number.
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Gets or sets the requested page size.
    /// </summary>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Gets the number of records to skip.
    /// </summary>
    public int Skip => (Page - 1) * PageSize;
}
