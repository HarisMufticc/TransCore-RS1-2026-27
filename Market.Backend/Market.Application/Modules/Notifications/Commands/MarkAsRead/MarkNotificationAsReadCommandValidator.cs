namespace Market.Application.Modules.Notifications.Commands.MarkAsRead;

public sealed class MarkNotificationAsReadCommandValidator : AbstractValidator<MarkNotificationAsReadCommand>
{
    public MarkNotificationAsReadCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID obavijesti mora biti veći od nule.");
    }
}
