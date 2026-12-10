namespace Market.Application.Modules.TransportOrders.Commands.Assign;

public sealed class AssignTransportOrderCommandValidator
    : AbstractValidator<AssignTransportOrderCommand>
{
    public AssignTransportOrderCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage(
                "ID transportnog naloga mora biti veći od nule.");

        RuleFor(x => x.DriverId)
            .GreaterThan(0)
            .WithMessage(
                "Potrebno je odabrati vozača.");

        RuleFor(x => x.VehicleId)
            .GreaterThan(0)
            .WithMessage(
                "Potrebno je odabrati vozilo.");
    }
}