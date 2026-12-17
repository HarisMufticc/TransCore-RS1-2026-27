using Market.Application.Modules.FinancialOverview.Common;

namespace Market.Application.Modules.FinancialOverview.Queries.GetById;

public sealed class GetFinancialOverviewQueryValidator : FinancialPeriodValidator<GetFinancialOverviewQuery>
{
    public GetFinancialOverviewQueryValidator()
    {
        RuleFor(x => x.TransportOrderId).GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");
    }
}
