namespace Market.Application.Modules.Clients.Commands.Delete;

public sealed class DeleteClientCommandValidator : AbstractValidator<DeleteClientCommand>
{
    public DeleteClientCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0)
            .WithMessage("ID klijenta mora biti veći od nule.");
    }
}
