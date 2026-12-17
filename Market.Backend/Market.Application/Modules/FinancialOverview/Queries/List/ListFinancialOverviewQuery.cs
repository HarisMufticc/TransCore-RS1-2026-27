using Market.Application.Modules.FinancialOverview.Common;

namespace Market.Application.Modules.FinancialOverview.Queries.List;

public sealed class ListFinancialOverviewQuery : FinancialPeriod, IRequest<ListFinancialOverviewResponse>
{
    public int? ClientId { get; init; }
    public OverviewPaging Paging { get; init; } = new();

    public sealed class OverviewPaging
    {
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = PageRequest.DefaultPageSize;
    }
}
