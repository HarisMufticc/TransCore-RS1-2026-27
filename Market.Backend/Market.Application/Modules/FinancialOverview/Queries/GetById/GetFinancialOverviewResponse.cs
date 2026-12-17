using Market.Application.Modules.FinancialOverview.Common;
using Market.Application.Modules.TransportExpenses.Common;

namespace Market.Application.Modules.FinancialOverview.Queries.GetById;

public sealed record GetFinancialOverviewResponse(
    FinancialOrderDto Order, DateOnly DateFrom, DateOnly DateTo,
    IReadOnlyList<TransportExpenseDto> Expenses)
{
    public decimal FilteredTotalExpenses { get; } = Expenses.Sum(x => x.Amount);
    public decimal FilteredFinancialResult => Order.AgreedPrice - FilteredTotalExpenses;
}
