namespace Market.Application.Modules.TransportExpenses.Commands.Delete;

public sealed class DeleteTransportExpenseCommandValidator : AbstractValidator<DeleteTransportExpenseCommand>
{
    public DeleteTransportExpenseCommandValidator()
    {
        RuleFor(x => x.TransportOrderId).GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");
        RuleFor(x => x.ExpenseId).GreaterThan(0)
            .WithMessage("ID troška mora biti veći od nule.");
    }
}
