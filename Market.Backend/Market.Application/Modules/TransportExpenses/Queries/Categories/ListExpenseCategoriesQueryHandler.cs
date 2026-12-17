using Market.Application.Modules.TransportExpenses.Common;

namespace Market.Application.Modules.TransportExpenses.Queries.Categories;

public sealed class ListExpenseCategoriesQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListExpenseCategoriesQuery, List<ExpenseCategoryDto>>
{
    public async Task<List<ExpenseCategoryDto>> Handle(ListExpenseCategoriesQuery request, CancellationToken ct)
    {
        TransportExpenseRules.RequireManager(currentUser);
        return await ctx.ExpenseCategories.AsNoTracking()
            .Where(x => x.IsEnabled && !x.IsDeleted)
            .OrderBy(x => x.Name).ThenBy(x => x.Id)
            .Select(x => new ExpenseCategoryDto(x.Id, x.Name))
            .ToListAsync(ct);
    }
}
