using Market.Domain.Entities.Transport;

namespace Market.Application.Modules.Vehicles.Commands.Update;

public sealed class UpdateVehicleCommandValidator : AbstractValidator<UpdateVehicleCommand>
{
    public UpdateVehicleCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0)
            .WithMessage("ID vozila mora biti veći od nule.");

        RuleFor(x => x.RegistrationPlate)
            .NotEmpty().WithMessage("Registarska oznaka je obavezna.")
            .MaximumLength(VehicleEntity.Constraints.RegistrationPlateMaxLength)
            .WithMessage("Registarska oznaka može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("Marka vozila je obavezna.")
            .MaximumLength(VehicleEntity.Constraints.BrandMaxLength)
            .WithMessage("Marka može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("Model vozila je obavezan.")
            .MaximumLength(VehicleEntity.Constraints.ModelMaxLength)
            .WithMessage("Model može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.RegistrationExpiryDate)
            .NotEmpty().WithMessage("Datum isteka registracije je obavezan.");
    }
}
