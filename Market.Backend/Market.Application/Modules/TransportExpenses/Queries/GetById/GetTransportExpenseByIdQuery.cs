using Market.Application.Modules.TransportExpenses.Common;

namespace Market.Application.Modules.TransportExpenses.Queries.GetById;

public sealed class GetTransportExpenseByIdQuery : IRequest<TransportExpenseDto>
{
    public int TransportOrderId { get; init; }
    public int ExpenseId { get; init; }
}
