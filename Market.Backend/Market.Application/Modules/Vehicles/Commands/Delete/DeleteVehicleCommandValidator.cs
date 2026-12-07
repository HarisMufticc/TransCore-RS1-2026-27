namespace Market.Application.Modules.Vehicles.Commands.Delete;

public sealed class DeleteVehicleCommandValidator : AbstractValidator<DeleteVehicleCommand>
{
    public DeleteVehicleCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0)
            .WithMessage("ID vozila mora biti veći od nule.");
    }
}
