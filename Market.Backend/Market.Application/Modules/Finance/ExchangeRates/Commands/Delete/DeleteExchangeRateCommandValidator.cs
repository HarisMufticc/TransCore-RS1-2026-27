namespace Market.Application.Modules.Finance.ExchangeRates.Commands.Delete;

public sealed class DeleteExchangeRateCommandValidator : AbstractValidator<DeleteExchangeRateCommand>
{
    public DeleteExchangeRateCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID kursa mora biti veći od nule.");
    }
}
