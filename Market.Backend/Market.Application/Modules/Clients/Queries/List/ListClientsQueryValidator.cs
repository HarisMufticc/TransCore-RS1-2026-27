using Market.Domain.Entities.Transport;

namespace Market.Application.Modules.Clients.Queries.List;

public sealed class ListClientsQueryValidator
    : AbstractValidator<ListClientsQuery>
{
    public ListClientsQueryValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(200).WithMessage("Pretraga može sadržavati najviše 200 znakova.");

        RuleFor(x => x.City)
            .MaximumLength(ClientEntity.Constraints.CityMaxLength)
            .WithMessage("Grad može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.Country)
            .MaximumLength(ClientEntity.Constraints.CountryMaxLength)
            .WithMessage("Država može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.SortBy)
            .Must(column => column != null && ListClientsQuery.SortColumns.ContainsKey(column))
            .WithMessage("Odabrana kolona za sortiranje nije dozvoljena.");

        RuleFor(x => x.SortDirection)
            .Must(direction => string.Equals(direction, "asc", StringComparison.OrdinalIgnoreCase)
                || string.Equals(direction, "desc", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Smjer sortiranja mora biti asc ili desc.");

        RuleFor(x => x.Paging.Page)
            .InclusiveBetween(1, 1_000_000).WithMessage("Broj stranice mora biti između 1 i 1000000.");

        RuleFor(x => x.Paging.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Veličina stranice mora biti između 1 i 100.");
    }
}
