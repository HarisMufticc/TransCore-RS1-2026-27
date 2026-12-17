using Market.Domain.Entities.Finance;
using Market.Domain.Enums;

namespace Market.Application.Modules.TransportExpenses.Common;

internal static class TransportExpenseRules
{
    public static int RequireManager(IAppCurrentUser user)
    {
        var id = user.UserId ?? throw new MarketUnauthorizedException("Korisnik nije autentifikovan.");
        if (!user.IsOwner && !user.IsDispatcher)
            throw new MarketForbiddenException("Nemate ovlaštenje za pristup troškovima.");
        return id;
    }

    public static async Task EnsureOrderAsync(IAppDbContext ctx, int orderId, bool writing, CancellationToken ct)
    {
        var status = await ctx.TransportOrders
            .Where(x => x.Id == orderId && !x.IsDeleted)
            .Select(x => (TransportOrderStatus?)x.Status)
            .SingleOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Transportni nalog nije pronađen.");

        if (writing && status == TransportOrderStatus.Closed)
            throw new MarketConflictException("Troškove zatvorenog naloga nije moguće mijenjati.");
    }

    public static async Task EnsureCategoryAsync(IAppDbContext ctx, int categoryId, CancellationToken ct)
    {
        if (!await ctx.ExpenseCategories.AnyAsync(x => x.Id == categoryId && x.IsEnabled && !x.IsDeleted, ct))
            throw new MarketNotFoundException("Kategorija troška ne postoji ili nije aktivna.");
    }

    public static async Task<TransportExpenseEntity> FindAsync(
        IAppDbContext ctx, int orderId, int expenseId, CancellationToken ct)
        => await ctx.TransportExpenses.SingleOrDefaultAsync(x =>
            x.Id == expenseId && x.TransportOrderId == orderId && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException("Trošak nije pronađen.");
}
