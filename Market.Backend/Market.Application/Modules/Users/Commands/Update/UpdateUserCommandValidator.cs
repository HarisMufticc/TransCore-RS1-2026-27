namespace Market.Application.Modules.Users.Commands.Update;

/// <summary>
/// Validates the data required to update an employee account.
/// </summary>
public sealed class UpdateUserCommandValidator
    : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        // Validate the identifier of the employee being updated.
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("ID korisnika nije ispravan.");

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

        // Validate optional address information.
        RuleFor(x => x.Address)
            .MaximumLength(200)
            .WithMessage("Adresa može sadržavati najviše 200 znakova.");

        // Validate optional city information.
        RuleFor(x => x.City)
            .MaximumLength(100)
            .WithMessage("Grad može sadržavati najviše 100 znakova.");
    }
}