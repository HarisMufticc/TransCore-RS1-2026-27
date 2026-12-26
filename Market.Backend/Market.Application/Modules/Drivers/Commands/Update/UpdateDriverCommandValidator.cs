using Market.Domain.Entities.Transport;

namespace Market.Application.Modules.Drivers.Commands.Update;

public sealed class UpdateDriverCommandValidator : AbstractValidator<UpdateDriverCommand>
{
    public UpdateDriverCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0)
            .WithMessage("ID vozača mora biti veći od nule.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Ime vozača je obavezno.")
            .MaximumLength(DriverEntity.Constraints.FirstNameMaxLength)
            .WithMessage("Ime može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Prezime vozača je obavezno.")
            .MaximumLength(DriverEntity.Constraints.LastNameMaxLength)
            .WithMessage("Prezime može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.PhoneNumber)
            .Must(value => string.IsNullOrWhiteSpace(value) || ContactValidation.IsPhone(value))
            .WithMessage("Broj telefona nije ispravan.")
            .MaximumLength(DriverEntity.Constraints.PhoneNumberMaxLength)
            .WithMessage("Telefon može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.DrivingLicenseNumber)
            .MaximumLength(DriverEntity.Constraints.DrivingLicenseNumberMaxLength)
            .WithMessage("Broj vozačke dozvole može sadržavati najviše {MaxLength} znakova.");
    }
}
