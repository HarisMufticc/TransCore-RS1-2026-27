namespace Market.Application.Modules.TransportOrders.Queries.FinancialSummary;

public sealed class GetTransportOrderFinancialSummaryQueryValidator : AbstractValidator<GetTransportOrderFinancialSummaryQuery>
{
    public GetTransportOrderFinancialSummaryQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");
    }
}
