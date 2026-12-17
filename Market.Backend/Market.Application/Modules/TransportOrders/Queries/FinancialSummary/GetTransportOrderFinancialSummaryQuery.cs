namespace Market.Application.Modules.TransportOrders.Queries.FinancialSummary;

public sealed class GetTransportOrderFinancialSummaryQuery : IRequest<GetTransportOrderFinancialSummaryQueryDto>
{
    public int Id { get; init; }
}
