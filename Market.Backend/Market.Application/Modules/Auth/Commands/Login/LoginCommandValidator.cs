namespace Market.Application.Modules.Auth.Commands.Login;

/// <summary>
/// FluentValidation validator for <see cref="LoginCommand"/>.
/// </summary>
public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email je obavezan.")
            .MaximumLength(MarketUserEntity.Constraints.EmailMaxLength).WithMessage("Email može imati najviše {MaxLength} znakova.")
            .Must(ContactValidation.IsEmail).WithMessage("Email nije ispravan.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Lozinka je obavezna.")
            .MinimumLength(6).WithMessage("Lozinka mora imati najmanje 6 znakova.");

        // Fingerprint is optional, but if provided, you can limit its length
        RuleFor(x => x.Fingerprint)
            .MaximumLength(256).WithMessage("Fingerprint može imati najviše 256 znakova.")
            .When(x => x.Fingerprint is not null);
    }
}