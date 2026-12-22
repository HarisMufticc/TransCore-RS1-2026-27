using Market.Application.Modules.FinancialOverview.Common;

namespace Market.Application.Modules.FinancialOverview.Queries.Report;

public sealed record FinancialSummaryReport(
    DateOnly DateFrom, DateOnly DateTo, int? ClientId, IReadOnlyList<FinancialOrderDto> Orders)
{
    // Sum the exact rows being printed, without a second database snapshot.
    public decimal TotalAgreedPrice { get; } = Orders.Sum(x => x.AgreedPrice);
    public decimal TotalExpenses { get; } = Orders.Sum(x => x.TotalExpenses);
    public decimal FinancialResult => TotalAgreedPrice - TotalExpenses;
}
