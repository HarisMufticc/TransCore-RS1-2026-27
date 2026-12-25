namespace Market.Application.Modules.Settings.Commands.UpdateTheme;

public sealed class UpdateThemeCommandValidator : AbstractValidator<UpdateThemeCommand>
{
    public UpdateThemeCommandValidator()
    {
        RuleFor(x => x.Theme)
            .NotNull().WithMessage("Odaberite temu.")
            .IsInEnum().WithMessage("Dozvoljena je samo svijetla ili tamna tema.");
    }
}
