namespace Market.Application.Modules.TransportExpenses.Queries.GetById;

public sealed class GetTransportExpenseByIdQueryValidator : AbstractValidator<GetTransportExpenseByIdQuery>
{
    public GetTransportExpenseByIdQueryValidator()
    {
        RuleFor(x => x.TransportOrderId).GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");
        RuleFor(x => x.ExpenseId).GreaterThan(0)
            .WithMessage("ID troška mora biti veći od nule.");
    }
}
