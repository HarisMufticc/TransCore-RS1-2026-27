namespace Market.Application.Modules.Finance.ExchangeRates.Queries.List;

public sealed class ListExchangeRatesQueryValidator : AbstractValidator<ListExchangeRatesQuery>
{
    public ListExchangeRatesQueryValidator()
    {
        RuleFor(x => x.Paging.Page).InclusiveBetween(1, 1_000_000)
            .WithMessage("Broj stranice mora biti između 1 i 1000000.");
        RuleFor(x => x.Paging.PageSize).InclusiveBetween(1, PageRequest.MaxPageSize)
            .WithMessage("Veličina stranice mora biti između 1 i {To}.");
        RuleFor(x => x.CurrencyCode)
            .Must(value => string.IsNullOrWhiteSpace(value) ||
                CurrencyCodeRules.IsValid(value.Trim()))
            .WithMessage("Oznaka valute mora imati tačno tri slova.");
    }
}
