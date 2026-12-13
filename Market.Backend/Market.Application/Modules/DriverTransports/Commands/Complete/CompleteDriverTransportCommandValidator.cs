namespace Market.Application.Modules.DriverTransports.Commands.Complete;

public sealed class CompleteDriverTransportCommandValidator : AbstractValidator<CompleteDriverTransportCommand>
{
    public CompleteDriverTransportCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");

        RuleFor(x => x.EndingMileageKm)
            .NotNull().WithMessage("Završna kilometraža je obavezna.")
            .GreaterThanOrEqualTo(0).WithMessage("Završna kilometraža ne može biti negativna.");
    }
}
