namespace Market.Application.Modules.Notifications.Commands.MarkAsRead;

public sealed record MarkNotificationAsReadCommand(int Id) : IRequest;
