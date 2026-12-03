namespace Market.Application.Modules.Clients.Queries.List;

public sealed class ListClientsQuery
    : BasePagedQuery<ListClientsQueryDto>
{
    public string? Search { get; init; }

    public string? City { get; init; }

    public string? Country { get; init; }
}