using Market.Application.Modules.FinancialOverview.Queries.GetById;
using Market.Application.Modules.FinancialOverview.Queries.Report;

namespace Market.Application.Abstractions;

public interface IFinancialReportPdfService
{
    byte[] GenerateOrder(string company, GetFinancialOverviewResponse report);
    byte[] GenerateSummary(string company, FinancialSummaryReport report);
}
