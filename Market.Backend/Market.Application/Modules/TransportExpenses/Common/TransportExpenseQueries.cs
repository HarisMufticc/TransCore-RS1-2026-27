using Market.Domain.Entities.Finance;

namespace Market.Application.Modules.TransportExpenses.Common;

internal static class TransportExpenseQueries
{
    // Preserve historical category names without including deleted expenses or orders.
    public static IQueryable<TransportExpenseEntity> ForOrder(IAppDbContext ctx, int orderId)
        => ctx.TransportExpenses.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.TransportOrderId == orderId && !x.IsDeleted && !x.TransportOrder.IsDeleted);

    public static IQueryable<TransportExpenseDto> Project(IQueryable<TransportExpenseEntity> expenses)
        => expenses.Select(x => new TransportExpenseDto
        {
            Id = x.Id,
            TransportOrderId = x.TransportOrderId,
            ExpenseCategoryId = x.ExpenseCategoryId,
            CategoryName = x.ExpenseCategory.Name,
            Amount = x.Amount,
            ExpenseDate = x.ExpenseDate,
            Description = x.Description,
            RecordedByUserId = x.RecordedByUserId
        });
}
