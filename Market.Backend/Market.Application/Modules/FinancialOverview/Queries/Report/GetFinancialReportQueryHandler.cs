using Market.Application.Modules.FinancialOverview.Common;
using Market.Application.Modules.FinancialOverview.Queries.GetById;
using Market.Application.Modules.TransportExpenses.Common;
using Market.Domain.Entities.Settings;

namespace Market.Application.Modules.FinancialOverview.Queries.Report;

public sealed class GetFinancialReportQueryHandler(
    IAppDbContext ctx, IAppCurrentUser currentUser, ISender sender, IFinancialReportPdfService pdf)
    : IRequestHandler<GetFinancialReportQuery, byte[]>
{
    public async Task<byte[]> Handle(GetFinancialReportQuery request, CancellationToken ct)
    {
        TransportExpenseRules.RequireManager(currentUser);
        var company = await ctx.CompanySettings.AsNoTracking()
            .Where(x => x.Id == CompanySettingsEntity.Constraints.SingletonId && !x.IsDeleted)
            .Select(x => x.Name).SingleOrDefaultAsync(ct);
        if (string.IsNullOrWhiteSpace(company)) company = "Naziv firme nije evidentiran";

        if (request.TransportOrderId is int id)
        {
            var detail = await sender.Send(new GetFinancialOverviewQuery
            {
                TransportOrderId = id,
                DateFrom = request.DateFrom,
                DateTo = request.DateTo
            }, ct);
            return pdf.GenerateOrder(company, detail);
        }

        var orders = FinancialOverviewQueries.ForPeriod(ctx, request, request.ClientId)
            .OrderByDescending(x => x.PlannedStartAtUtc).ThenByDescending(x => x.Id);
        var rows = await FinancialOverviewQueries.Project(orders).ToListAsync(ct);
        return pdf.GenerateSummary(company, new FinancialSummaryReport(
            request.DateFrom, request.DateTo, request.ClientId, rows));
    }
}
