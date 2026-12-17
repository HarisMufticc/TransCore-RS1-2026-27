using Market.Application.Modules.TransportExpenses.Common;

namespace Market.Application.Modules.TransportExpenses.Queries.GetById;

public sealed class GetTransportExpenseByIdQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetTransportExpenseByIdQuery, TransportExpenseDto>
{
    public async Task<TransportExpenseDto> Handle(GetTransportExpenseByIdQuery request, CancellationToken ct)
    {
        TransportExpenseRules.RequireManager(currentUser);
        var query = TransportExpenseQueries.ForOrder(ctx, request.TransportOrderId)
            .Where(x => x.Id == request.ExpenseId);
        return await TransportExpenseQueries.Project(query).SingleOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Trošak nije pronađen.");
    }
}
