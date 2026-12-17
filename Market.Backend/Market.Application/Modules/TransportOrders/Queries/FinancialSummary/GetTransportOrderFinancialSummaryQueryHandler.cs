using Market.Application.Modules.TransportExpenses.Common;

namespace Market.Application.Modules.TransportOrders.Queries.FinancialSummary;

public sealed class GetTransportOrderFinancialSummaryQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetTransportOrderFinancialSummaryQuery, GetTransportOrderFinancialSummaryQueryDto>
{
    public async Task<GetTransportOrderFinancialSummaryQueryDto> Handle(
        GetTransportOrderFinancialSummaryQuery request, CancellationToken ct)
    {
        TransportExpenseRules.RequireManager(currentUser);
        var expenses = TransportExpenseQueries.ForOrder(ctx, request.Id);

        return await ctx.TransportOrders.AsNoTracking()
            .Where(order => order.Id == request.Id && !order.IsDeleted)
            .Select(order => new GetTransportOrderFinancialSummaryQueryDto(
                order.Id, order.AgreedPrice, expenses.Sum(expense => expense.Amount)))
            .SingleOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Transportni nalog nije pronađen.");
    }
}
