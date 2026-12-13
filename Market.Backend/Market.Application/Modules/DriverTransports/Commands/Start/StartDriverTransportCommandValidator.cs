namespace Market.Application.Modules.DriverTransports.Commands.Start;

public sealed class StartDriverTransportCommandValidator : AbstractValidator<StartDriverTransportCommand>
{
    public StartDriverTransportCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");
    }
}
