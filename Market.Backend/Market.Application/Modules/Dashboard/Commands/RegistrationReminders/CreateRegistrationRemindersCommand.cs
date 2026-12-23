namespace Market.Application.Modules.Dashboard.Commands.RegistrationReminders;

public sealed record CreateRegistrationRemindersCommand(DateOnly Today) : IRequest<int>;
