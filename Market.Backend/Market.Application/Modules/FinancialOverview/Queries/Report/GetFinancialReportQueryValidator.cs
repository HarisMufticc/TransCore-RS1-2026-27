using Market.Application.Modules.FinancialOverview.Common;

namespace Market.Application.Modules.FinancialOverview.Queries.Report;

public sealed class GetFinancialReportQueryValidator : FinancialPeriodValidator<GetFinancialReportQuery>
{
    public GetFinancialReportQueryValidator()
    {
        RuleFor(x => x.TransportOrderId).GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");
        RuleFor(x => x.ClientId).GreaterThan(0)
            .WithMessage("ID klijenta mora biti veći od nule.");
    }
}
