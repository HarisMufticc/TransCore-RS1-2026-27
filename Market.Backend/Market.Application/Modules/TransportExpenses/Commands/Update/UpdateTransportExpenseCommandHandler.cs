using Market.Application.Modules.TransportExpenses.Common;

namespace Market.Application.Modules.TransportExpenses.Commands.Update;

public sealed class UpdateTransportExpenseCommandHandler(
    IAppDbContext ctx, IAppCurrentUser currentUser, ITransactionService transactionService)
    : IRequestHandler<UpdateTransportExpenseCommand>
{
    public async Task Handle(UpdateTransportExpenseCommand request, CancellationToken ct)
    {
        TransportExpenseRules.RequireManager(currentUser);

        await transactionService.ExecuteSerializableAsync(async token =>
        {
            await TransportExpenseRules.EnsureOrderAsync(ctx, request.TransportOrderId, true, token);
            var expense = await TransportExpenseRules.FindAsync(
                ctx, request.TransportOrderId, request.ExpenseId, token);
            await TransportExpenseRules.EnsureCategoryAsync(ctx, request.ExpenseCategoryId, token);

            expense.ExpenseCategoryId = request.ExpenseCategoryId;
            expense.Amount = request.Amount!.Value;
            expense.ExpenseDate = request.ExpenseDate;
            expense.Description = request.Description.Trim();
            await ctx.SaveChangesAsync(token);
        }, ct);
    }
}
