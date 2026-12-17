using Market.Domain.Entities.Finance;

namespace Market.Application.Modules.TransportExpenses.Commands.Update;

public sealed class UpdateTransportExpenseCommandValidator : AbstractValidator<UpdateTransportExpenseCommand>
{
    public UpdateTransportExpenseCommandValidator()
    {
        RuleFor(x => x.TransportOrderId).GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");
        RuleFor(x => x.ExpenseId).GreaterThan(0)
            .WithMessage("ID troška mora biti veći od nule.");
        RuleFor(x => x.ExpenseCategoryId).GreaterThan(0)
            .WithMessage("Odaberite kategoriju troška.");
        RuleFor(x => x.Amount)
            .NotNull().WithMessage("Iznos je obavezan.")
            .GreaterThanOrEqualTo(0m).WithMessage("Iznos ne može biti negativan.")
            .PrecisionScale(TransportExpenseEntity.Constraints.AmountPrecision,
                TransportExpenseEntity.Constraints.AmountScale, false)
            .WithMessage("Iznos može imati najviše 16 cifara prije zareza i dvije decimale.");
        RuleFor(x => x.ExpenseDate).NotEmpty().WithMessage("Datum troška je obavezan.");
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Opis troška je obavezan.")
            .MaximumLength(TransportExpenseEntity.Constraints.DescriptionMaxLength)
            .WithMessage("Opis troška može imati najviše {MaxLength} znakova.");
    }
}
