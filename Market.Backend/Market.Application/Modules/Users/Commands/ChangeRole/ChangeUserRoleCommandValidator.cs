using Market.Domain.Enums;

namespace Market.Application.Modules.Users.Commands.ChangeRole;

/// <summary>
/// Validates employee role change requests.
/// </summary>
public sealed class ChangeUserRoleCommandValidator
    : AbstractValidator<ChangeUserRoleCommand>
{
    public ChangeUserRoleCommandValidator()
    {
        // Validate the employee identifier.
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("ID korisnika nije ispravan.");

        // Allow only valid employee roles.
        RuleFor(x => x.Role)
            .IsInEnum()
            .WithMessage("Odabrana uloga nije ispravna.")
            .Must(role =>
                role == UserRole.Dispatcher
                || role == UserRole.Driver)
            .WithMessage(
                "Dozvoljene uloge su dispečer i vozač.");
    }
}