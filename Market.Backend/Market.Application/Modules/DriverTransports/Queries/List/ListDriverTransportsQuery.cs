using Market.Domain.Enums;

namespace Market.Application.Modules.DriverTransports.Queries.List;

public sealed class ListDriverTransportsQuery
    : BasePagedQuery<ListDriverTransportsQueryDto>
{
    public string? Search { get; init; }

    public TransportOrderStatus? Status { get; init; }
}