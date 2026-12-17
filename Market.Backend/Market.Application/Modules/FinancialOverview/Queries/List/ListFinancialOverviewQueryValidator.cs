using Market.Application.Modules.FinancialOverview.Common;

namespace Market.Application.Modules.FinancialOverview.Queries.List;

public sealed class ListFinancialOverviewQueryValidator : FinancialPeriodValidator<ListFinancialOverviewQuery>
{
    public ListFinancialOverviewQueryValidator()
    {
        RuleFor(x => x.ClientId).GreaterThan(0).WithMessage("ID klijenta mora biti veći od nule.");
        RuleFor(x => x.Paging.Page).InclusiveBetween(1, 1_000_000)
            .WithMessage("Broj stranice mora biti između 1 i 1000000.");
        RuleFor(x => x.Paging.PageSize).InclusiveBetween(1, 100)
            .WithMessage("Veličina stranice mora biti između 1 i 100.");
    }
}
