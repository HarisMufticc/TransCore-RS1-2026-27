namespace Market.Application.Common;

/// <summary>
/// Paging parameters for list queries (query string: <c>paging.page</c>, <c>paging.pageSize</c>).
/// Keep submitted values intact until the query validator checks the bounds.
/// </summary>
public sealed class PageRequest
{
    /// <summary>Page size used when the client does not send one.</summary>
    public const int DefaultPageSize = 10;

    /// <summary>Upper limit for <see cref="PageSize"/> (the client may use it to load whole lists, e.g. for dropdowns).</summary>
    public const int MaxPageSize = 1000;

    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = DefaultPageSize;

    [JsonIgnore]
    public int SkipCount => (Page - 1) * PageSize;
}
