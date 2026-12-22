using Market.Application.Modules.FinancialOverview.Common;

namespace Market.Application.Modules.FinancialOverview.Queries.Report;

public sealed class GetFinancialReportQuery : FinancialPeriod, IRequest<byte[]>
{
    public int? TransportOrderId { get; init; }
    public int? ClientId { get; init; }
}
