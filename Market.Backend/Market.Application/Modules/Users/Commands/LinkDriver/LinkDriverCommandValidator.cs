namespace Market.Application.Modules.Users.Commands.LinkDriver;

/// <summary>
/// Validates driver account association requests.
/// </summary>
public sealed class LinkDriverCommandValidator
    : AbstractValidator<LinkDriverCommand>
{
    public LinkDriverCommandValidator()
    {
        // Validate the user account identifier.
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("ID korisnika nije ispravan.");

        // Validate the driver identifier only when it is provided.
        // A null value represents a valid unlink operation.
        RuleFor(x => x.DriverId)
            .GreaterThan(0)
            .WithMessage("ID vozača nije ispravan.")
            .When(x => x.DriverId.HasValue);
    }
}