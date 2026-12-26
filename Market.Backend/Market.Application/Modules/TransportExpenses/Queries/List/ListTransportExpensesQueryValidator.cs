namespace Market.Application.Modules.TransportExpenses.Queries.List;

public sealed class ListTransportExpensesQueryValidator : AbstractValidator<ListTransportExpensesQuery>
{
    public ListTransportExpensesQueryValidator()
    {
        RuleFor(x => x.TransportOrderId).GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");
        RuleFor(x => x.ExpenseCategoryId).GreaterThan(0)
            .WithMessage("ID kategorije mora biti veći od nule.");
        RuleFor(x => x.DateFrom).NotEqual(DateOnly.MinValue).WithMessage("Početni datum nije ispravan.");
        RuleFor(x => x.DateTo).NotEqual(DateOnly.MinValue).WithMessage("Krajnji datum nije ispravan.");
        RuleFor(x => x.DateTo).GreaterThanOrEqualTo(x => x.DateFrom)
            .When(x => x.DateFrom.HasValue && x.DateTo.HasValue)
            .WithMessage("Krajnji datum ne može biti prije početnog datuma.");
        RuleFor(x => x.Paging.Page).InclusiveBetween(1, 1_000_000)
            .WithMessage("Broj stranice mora biti između 1 i 1000000.");
        RuleFor(x => x.Paging.PageSize).InclusiveBetween(1, 100)
            .WithMessage("Veličina stranice mora biti između 1 i 100.");
    }
}
