using Market.Domain.Enums;

namespace Market.Application.Modules.Users.Commands.Create;

/// <summary>
/// Validates the information required to create an employee account.
/// </summary>
public sealed class CreateUserCommandValidator
    : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        // Validate the employee's first name.
        RuleFor(x => x.Firstname)
            .NotEmpty()
            .WithMessage("Ime je obavezno.")
            .MaximumLength(100)
            .WithMessage("Ime može sadržavati najviše 100 znakova.");

        // Validate the employee's last name.
        RuleFor(x => x.Lastname)
            .NotEmpty()
            .WithMessage("Prezime je obavezno.")
            .MaximumLength(100)
            .WithMessage("Prezime može sadržavati najviše 100 znakova.");

        // Validate the email address used for authentication.
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email adresa je obavezna.")
            .Must(ContactValidation.IsEmail)
            .WithMessage("Email adresa nije ispravna.")
            .MaximumLength(200)
            .WithMessage("Email može sadržavati najviše 200 znakova.");

        // Apply the existing application password policy.
        RuleFor(x => x.Password)
     .NotEmpty()
     .WithMessage("Lozinka je obavezna.");

        RuleFor(x => x.Password)
            .ValidPassword()
            .When(x => !string.IsNullOrEmpty(x.Password));

        // Validate optional address information.
        RuleFor(x => x.Address)
            .MaximumLength(200)
            .WithMessage("Adresa može sadržavati najviše 200 znakova.");

        // Validate optional city information.
        RuleFor(x => x.City)
            .MaximumLength(100)
            .WithMessage("Grad može sadržavati najviše 100 znakova.");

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