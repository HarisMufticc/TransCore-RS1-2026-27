namespace Market.Application.Modules.Drivers.Queries.List;

public sealed class ListDriversQueryValidator
    : AbstractValidator<ListDriversQuery>
{
    public ListDriversQueryValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(200)
            .WithMessage(
                "Pretraga može sadržavati najviše 200 znakova.");

        RuleFor(x => x.Paging.Page)
            .InclusiveBetween(1, 1_000_000)
            .WithMessage(
                "Broj stranice mora biti između 1 i 1000000.");

        RuleFor(x => x.Paging.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage(
                "Veličina stranice mora biti između 1 i 100.");
    }
}