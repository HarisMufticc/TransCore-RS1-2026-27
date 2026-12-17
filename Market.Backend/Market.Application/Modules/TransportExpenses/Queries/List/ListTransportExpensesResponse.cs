using Market.Application.Modules.TransportExpenses.Common;

namespace Market.Application.Modules.TransportExpenses.Queries.List;

public sealed record ListTransportExpensesResponse(PageResult<TransportExpenseDto> Expenses, decimal TotalAmount)
{
    public string Currency => "BAM";
}
