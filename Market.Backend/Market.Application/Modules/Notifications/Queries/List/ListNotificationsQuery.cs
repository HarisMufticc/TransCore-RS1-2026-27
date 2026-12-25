using Market.Domain.Enums;

namespace Market.Application.Modules.Notifications.Queries.List;

public sealed class ListNotificationsQuery : BasePagedQuery<NotificationDto> { }

public sealed record NotificationDto(
    int Id, NotificationType Type, string Title, string Message,
    DateTime CreatedAtUtc, DateTime? ReadAtUtc, int? TransportOrderId,
    int? CmrDocumentId, int? VehicleId, DateOnly? RegistrationExpiryDate)
{
    public bool IsRead => ReadAtUtc.HasValue;
}
