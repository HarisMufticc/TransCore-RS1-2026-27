using Market.Application.Modules.TransportExpenses.Common;

namespace Market.Application.Modules.TransportExpenses.Queries.List;

public sealed class ListTransportExpensesQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListTransportExpensesQuery, ListTransportExpensesResponse>
{
    public async Task<ListTransportExpensesResponse> Handle(ListTransportExpensesQuery request, CancellationToken ct)
    {
        TransportExpenseRules.RequireManager(currentUser);
        await TransportExpenseRules.EnsureOrderAsync(ctx, request.TransportOrderId, false, ct);

        var query = TransportExpenseQueries.ForOrder(ctx, request.TransportOrderId);
        var total = await query.SumAsync(x => x.Amount, ct);

        if (request.ExpenseCategoryId is int categoryId)
            query = query.Where(x => x.ExpenseCategoryId == categoryId);
        if (request.DateFrom is DateOnly fromDate)
            query = query.Where(x => x.ExpenseDate >= fromDate);
        if (request.DateTo is DateOnly toDate)
            query = query.Where(x => x.ExpenseDate <= toDate);

        var ordered = query.OrderByDescending(x => x.ExpenseDate).ThenByDescending(x => x.Id);
        var paging = new PageRequest { Page = request.Paging.Page, PageSize = request.Paging.PageSize };
        var page = await PageResult<TransportExpenseDto>.FromQueryableAsync(
            TransportExpenseQueries.Project(ordered), paging, ct);
        return new ListTransportExpensesResponse(page, total);
    }
}
