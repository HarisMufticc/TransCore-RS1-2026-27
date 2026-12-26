using Market.Domain.Entities.Transport;

namespace Market.Application.Modules.Drivers.Commands.Create;

public sealed class CreateDriverCommandValidator
    : AbstractValidator<CreateDriverCommand>
{
    public CreateDriverCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Ime vozača je obavezno.")
            .MaximumLength(DriverEntity.Constraints.FirstNameMaxLength)
            .WithMessage("Dozvoljeno je najviše {MaxLength} znakova.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Prezime vozača je obavezno.")
            .MaximumLength(DriverEntity.Constraints.LastNameMaxLength)
            .WithMessage("Dozvoljeno je najviše {MaxLength} znakova.");

        RuleFor(x => x.PhoneNumber)
            .Must(value => string.IsNullOrWhiteSpace(value) || ContactValidation.IsPhone(value))
            .WithMessage("Broj telefona nije ispravan.")
            .MaximumLength(DriverEntity.Constraints.PhoneNumberMaxLength)
            .WithMessage("Dozvoljeno je najviše {MaxLength} znakova.");

        RuleFor(x => x.DrivingLicenseNumber)
            .MaximumLength(
                DriverEntity.Constraints.DrivingLicenseNumberMaxLength)
            .WithMessage("Dozvoljeno je najviše {MaxLength} znakova.");
    }
}