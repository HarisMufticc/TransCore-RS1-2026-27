namespace Market.Application.Modules.TransportOrders.Queries.List;

public sealed class ListTransportOrdersQueryValidator
    : AbstractValidator<ListTransportOrdersQuery>
{
    public ListTransportOrdersQueryValidator()
    {
        // Search
        RuleFor(x => x.Search)
            .MaximumLength(200)
            .WithMessage(
                "Pretraga može sadržavati najviše 200 znakova.");

        // Client filter
        RuleFor(x => x.ClientId)
            .GreaterThan(0)
            .WithMessage("ID klijenta mora biti veći od 0.")
            .When(x => x.ClientId.HasValue);

        // Status filter
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Odabrani status transportnog naloga nije ispravan.")
            .When(x => x.Status.HasValue);

        // Planned date range
        RuleFor(x => x.PlannedFromUtc)
            .Must(date =>
                !date.HasValue ||
                (date.Value != default &&
                 date.Value.Kind == DateTimeKind.Utc))
            .WithMessage(
                "Početak vremenskog raspona mora biti ispravan UTC termin.");

        RuleFor(x => x.PlannedToUtc)
            .Must(date =>
                !date.HasValue ||
                (date.Value != default &&
                 date.Value.Kind == DateTimeKind.Utc))
            .WithMessage(
                "Završetak vremenskog raspona mora biti ispravan UTC termin.");

        RuleFor(x => x.PlannedToUtc)
            .Must((query, plannedTo) =>
                !query.PlannedFromUtc.HasValue ||
                !plannedTo.HasValue ||
                plannedTo.Value > query.PlannedFromUtc.Value)
            .WithMessage(
                "Završetak vremenskog raspona mora biti nakon početka.");

        // Pagination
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