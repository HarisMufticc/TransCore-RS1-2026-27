using Market.Application.Modules.FinancialOverview.Common;
using Market.Application.Modules.TransportExpenses.Common;

namespace Market.Application.Modules.FinancialOverview.Queries.GetById;

public sealed class GetFinancialOverviewQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetFinancialOverviewQuery, GetFinancialOverviewResponse>
{
    public async Task<GetFinancialOverviewResponse> Handle(GetFinancialOverviewQuery request, CancellationToken ct)
    {
        TransportExpenseRules.RequireManager(currentUser);
        var orders = FinancialOverviewQueries.Orders(ctx).Where(x => x.Id == request.TransportOrderId);
        var order = await FinancialOverviewQueries.Project(orders).SingleOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Transportni nalog nije pronađen.");

        var expenses = TransportExpenseQueries.ForOrder(ctx, request.TransportOrderId)
            .Where(x => x.ExpenseDate >= request.DateFrom && x.ExpenseDate <= request.DateTo)
            .OrderBy(x => x.ExpenseDate).ThenBy(x => x.Id);

        return new GetFinancialOverviewResponse(order, request.DateFrom, request.DateTo,
            await TransportExpenseQueries.Project(expenses).ToListAsync(ct));
    }
}
