namespace Market.Application.Modules.Notifications.Queries.List;

public sealed class ListNotificationsQueryValidator : AbstractValidator<ListNotificationsQuery>
{
    public ListNotificationsQueryValidator()
    {
        RuleFor(x => x.Paging.Page).InclusiveBetween(1, 1_000_000)
            .WithMessage("Broj stranice mora biti između 1 i 1000000.");
        RuleFor(x => x.Paging.PageSize).InclusiveBetween(1, 100)
            .WithMessage("Veličina stranice mora biti između 1 i 100.");
    }
}
