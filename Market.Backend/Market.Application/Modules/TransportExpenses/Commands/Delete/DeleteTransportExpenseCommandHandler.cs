using Market.Application.Modules.TransportExpenses.Common;

namespace Market.Application.Modules.TransportExpenses.Commands.Delete;

public sealed class DeleteTransportExpenseCommandHandler(
    IAppDbContext ctx, IAppCurrentUser currentUser, ITransactionService transactionService)
    : IRequestHandler<DeleteTransportExpenseCommand>
{
    public async Task Handle(DeleteTransportExpenseCommand request, CancellationToken ct)
    {
        TransportExpenseRules.RequireManager(currentUser);

        await transactionService.ExecuteSerializableAsync(async token =>
        {
            await TransportExpenseRules.EnsureOrderAsync(ctx, request.TransportOrderId, true, token);
            var expense = await TransportExpenseRules.FindAsync(
                ctx, request.TransportOrderId, request.ExpenseId, token);

            // DatabaseContext converts Remove into an audited soft delete.
            ctx.TransportExpenses.Remove(expense);
            await ctx.SaveChangesAsync(token);
        }, ct);
    }
}
