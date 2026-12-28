namespace Market.Application.Modules.TransportOrders.Commands.Cancel;

public sealed class CancelTransportOrderCommandValidator : AbstractValidator<CancelTransportOrderCommand>
{
    public CancelTransportOrderCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");
    }
}
