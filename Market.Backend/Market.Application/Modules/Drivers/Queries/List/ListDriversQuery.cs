namespace Market.Application.Modules.Drivers.Queries.List;

public sealed class ListDriversQuery
    : BasePagedQuery<ListDriversQueryDto>
{
    public string? Search { get; init; }

    public bool? IsEnabled { get; init; }

    public bool? HasUserAccount { get; init; }
}