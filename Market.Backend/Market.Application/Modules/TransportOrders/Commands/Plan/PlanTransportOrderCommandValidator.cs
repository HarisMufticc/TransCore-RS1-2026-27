namespace Market.Application.Modules.TransportOrders.Commands.Plan;

public sealed class PlanTransportOrderCommandValidator
    : AbstractValidator<PlanTransportOrderCommand>
{
    public PlanTransportOrderCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage(
                "ID transportnog naloga mora biti veći od nule.");
    }
}