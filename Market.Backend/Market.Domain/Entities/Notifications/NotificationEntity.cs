using Market.Domain.Common;
using Market.Domain.Entities.Documents;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Transport;
using Market.Domain.Enums;

namespace Market.Domain.Entities.Notifications;

/// <summary>
/// Represents an internal notification for a specific recipient and event.
/// </summary>
public class NotificationEntity : BaseEntity
{
    public int RecipientUserId { get; set; }

    public NotificationType Type { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public int? CmrDocumentId { get; set; }

    public int? VehicleId { get; set; }

    public DateOnly? RegistrationExpiryDate { get; set; }

    public DateTime? ReadAtUtc { get; set; }

    public string DeduplicationKey { get; set; } = string.Empty;

    public MarketUserEntity RecipientUser { get; set; } = null!;

    public CmrDocumentEntity? CmrDocument { get; set; }

    public VehicleEntity? Vehicle { get; set; }

    public static class Constraints
    {
        public const int TitleMaxLength = 150;
        public const int MessageMaxLength = 1500;
        public const int DeduplicationKeyMaxLength = 160;
        public const int RegistrationWarningDays = 30;
    }
}
