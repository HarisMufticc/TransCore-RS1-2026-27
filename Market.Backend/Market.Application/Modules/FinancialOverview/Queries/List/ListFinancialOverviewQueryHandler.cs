using Market.Application.Modules.FinancialOverview.Common;
using Market.Application.Modules.TransportExpenses.Common;

namespace Market.Application.Modules.FinancialOverview.Queries.List;

public sealed class ListFinancialOverviewQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListFinancialOverviewQuery, ListFinancialOverviewResponse>
{
    public async Task<ListFinancialOverviewResponse> Handle(ListFinancialOverviewQuery request, CancellationToken ct)
    {
        TransportExpenseRules.RequireManager(currentUser);
        var orders = FinancialOverviewQueries.ForPeriod(ctx, request, request.ClientId);

        // Apply the period to orders only. Include all their expenses, even outside the period.
        var prices = await orders.SumAsync(x => x.AgreedPrice, ct);
        var expenses = await orders.SelectMany(x => x.Expenses)
            .Where(x => !x.IsDeleted).SumAsync(x => x.Amount, ct);

        var ordered = orders.OrderByDescending(x => x.PlannedStartAtUtc).ThenByDescending(x => x.Id);
        var paging = new PageRequest { Page = request.Paging.Page, PageSize = request.Paging.PageSize };
        var page = await PageResult<FinancialOrderDto>.FromQueryableAsync(
            FinancialOverviewQueries.Project(ordered), paging, ct);

        return new ListFinancialOverviewResponse(page, prices, expenses);
    }
}
