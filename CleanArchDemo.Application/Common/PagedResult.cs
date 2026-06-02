namespace CleanArchDemo.Application.Common;

/// <summary>
/// Represents a paged query result.
/// </summary>
public sealed class PagedResult<T>
{
    /// <summary>
    /// Gets or sets the current page number.
    /// </summary>
    public int Page { get; set; }

    /// <summary>
    /// Gets or sets the page size.
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Gets or sets the total number of items.
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Gets or sets the result items.
    /// </summary>
    public IReadOnlyCollection<T> Items { get; set; } = Array.Empty<T>();
}
