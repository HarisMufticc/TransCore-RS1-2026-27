namespace Market.Application.Modules.TransportOrders.Commands.Close;

public sealed class CloseTransportOrderCommandValidator : AbstractValidator<CloseTransportOrderCommand>
{
    public CloseTransportOrderCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");
    }
}
