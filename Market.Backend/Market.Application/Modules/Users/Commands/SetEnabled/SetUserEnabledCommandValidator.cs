namespace Market.Application.Modules.Users.Commands.SetEnabled;

/// <summary>
/// Validates employee account status change requests.
/// </summary>
public sealed class SetUserEnabledCommandValidator
    : AbstractValidator<SetUserEnabledCommand>
{
    public SetUserEnabledCommandValidator()
    {
        // Validate the identifier of the employee account.
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("ID korisnika nije ispravan.");
    }
}