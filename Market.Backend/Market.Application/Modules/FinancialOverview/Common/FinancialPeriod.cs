namespace Market.Application.Modules.FinancialOverview.Common;

public abstract class FinancialPeriod
{
    public DateOnly DateFrom { get; init; }
    public DateOnly DateTo { get; init; }
}

public abstract class FinancialPeriodValidator<T> : AbstractValidator<T> where T : FinancialPeriod
{
    protected FinancialPeriodValidator()
    {
        RuleFor(x => x.DateFrom).NotEmpty().WithMessage("Početni datum je obavezan.");
        RuleFor(x => x.DateTo).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Krajnji datum je obavezan.")
            .GreaterThanOrEqualTo(x => x.DateFrom)
            .WithMessage("Krajnji datum ne može biti prije početnog datuma.");
    }
}
