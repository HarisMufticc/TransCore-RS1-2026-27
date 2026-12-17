using Market.Application.Modules.FinancialOverview.Common;

namespace Market.Application.Modules.FinancialOverview.Queries.GetById;

public sealed class GetFinancialOverviewQuery : FinancialPeriod, IRequest<GetFinancialOverviewResponse>
{
    [JsonIgnore]
    public int TransportOrderId { get; set; }
}
