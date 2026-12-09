using Market.Domain.Enums;

namespace Market.Application.Modules.TransportOrders.Queries.List;

public sealed class ListTransportOrdersQuery
    : BasePagedQuery<ListTransportOrdersQueryDto>
{
    public string? Search { get; init; }

    public int? ClientId { get; init; }

    public TransportOrderStatus? Status { get; init; }

    public DateTime? PlannedFromUtc { get; init; }

    public DateTime? PlannedToUtc { get; init; }
}