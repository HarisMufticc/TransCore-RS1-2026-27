using Market.Domain.Entities.Transport;

namespace Market.Application.Modules.FinancialOverview.Common;

internal static class FinancialOverviewQueries
{
    private static readonly TimeZoneInfo Sarajevo = TimeZoneInfo.FindSystemTimeZoneById("Europe/Sarajevo");

    // Preserve historical client names. Explicitly exclude deleted orders and expenses.
    public static IQueryable<TransportOrderEntity> Orders(IAppDbContext ctx)
        => ctx.TransportOrders.IgnoreQueryFilters().AsNoTracking().Where(x => !x.IsDeleted);

    public static IQueryable<TransportOrderEntity> ForPeriod(
        IAppDbContext ctx, FinancialPeriod period, int? clientId)
    {
        var start = MidnightUtc(period.DateFrom);
        var orders = Orders(ctx).Where(x => x.PlannedStartAtUtc >= start);
        if (period.DateTo < DateOnly.MaxValue)
        {
            // Convert each boundary separately to account for daylight saving time.
            var end = MidnightUtc(period.DateTo.AddDays(1));
            orders = orders.Where(x => x.PlannedStartAtUtc < end);
        }

        return clientId.HasValue ? orders.Where(x => x.ClientId == clientId.Value) : orders;
    }

    private static DateTime MidnightUtc(DateOnly date)
        => TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(TimeOnly.MinValue), Sarajevo);

    public static IQueryable<FinancialOrderDto> Project(IQueryable<TransportOrderEntity> orders)
        => orders.Select(x => new FinancialOrderDto(
            x.Id, x.ClientId, x.Client.Name, x.PlannedStartAtUtc,
            x.LoadingAddress, x.UnloadingAddress, x.AgreedPrice,
            x.Expenses.Where(e => !e.IsDeleted).Sum(e => e.Amount)));
}
