using Market.Application.Modules.TransportExpenses.Common;
using Market.Domain.Entities.Finance;

namespace Market.Application.Modules.TransportExpenses.Commands.Create;

public sealed class CreateTransportExpenseCommandHandler(
    IAppDbContext ctx, IAppCurrentUser currentUser, ITransactionService transactionService)
    : IRequestHandler<CreateTransportExpenseCommand, int>
{
    public async Task<int> Handle(CreateTransportExpenseCommand request, CancellationToken ct)
    {
        var userId = TransportExpenseRules.RequireManager(currentUser);
        var id = 0;

        await transactionService.ExecuteSerializableAsync(async token =>
        {
            await TransportExpenseRules.EnsureOrderAsync(ctx, request.TransportOrderId, true, token);
            await TransportExpenseRules.EnsureCategoryAsync(ctx, request.ExpenseCategoryId, token);

            var expense = new TransportExpenseEntity
            {
                TransportOrderId = request.TransportOrderId,
                ExpenseCategoryId = request.ExpenseCategoryId,
                Amount = request.Amount!.Value,
                ExpenseDate = request.ExpenseDate,
                Description = request.Description.Trim(),
                RecordedByUserId = userId
            };
            ctx.TransportExpenses.Add(expense);
            await ctx.SaveChangesAsync(token);
            id = expense.Id;
        }, ct);

        return id;
    }
}
