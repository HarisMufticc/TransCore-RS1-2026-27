namespace Market.Application.Modules.Drivers.Commands.Delete;

public sealed class DeleteDriverCommandValidator : AbstractValidator<DeleteDriverCommand>
{
    public DeleteDriverCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0)
            .WithMessage("ID vozača mora biti veći od nule.");
    }
}
