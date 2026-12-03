namespace Market.Application.Modules.Users.Queries.List;

/// <summary>
/// Validates user list filters and pagination parameters.
/// </summary>
public sealed class ListUsersQueryValidator
    : AbstractValidator<ListUsersQuery>
{
    public ListUsersQueryValidator()
    {
        // Limit the length of the search expression.
        RuleFor(x => x.Search)
            .MaximumLength(200)
            .WithMessage(
                "Pretraga može sadržavati najviše 200 znakova.");

        // Validate the role only when a filter is provided.
        RuleFor(x => x.Role)
            .IsInEnum()
            .WithMessage("Odabrana uloga nije ispravna.")
            .When(x => x.Role.HasValue);

        // Limit the maximum requested page number.
        RuleFor(x => x.Paging.Page)
            .InclusiveBetween(1, 1_000_000)
            .WithMessage("Broj stranice nije ispravan.");

        // Prevent excessively large database queries.
        RuleFor(x => x.Paging.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage(
                "Veličina stranice mora biti između 1 i 100.");
    }
}