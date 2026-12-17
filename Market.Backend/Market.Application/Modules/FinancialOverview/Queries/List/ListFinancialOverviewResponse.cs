using Market.Application.Modules.FinancialOverview.Common;

namespace Market.Application.Modules.FinancialOverview.Queries.List;

public sealed record ListFinancialOverviewResponse(
    PageResult<FinancialOrderDto> Orders, decimal TotalAgreedPrice, decimal TotalExpenses)
{
    public decimal FinancialResult => TotalAgreedPrice - TotalExpenses;
    public string Currency => "BAM";
    public string? Message => Orders.TotalItems == 0 ? "Nema naloga za odabrani period i filtere." : null;
}
