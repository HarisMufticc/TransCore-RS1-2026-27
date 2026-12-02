using Market.Domain.Common;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Notifications;
using Market.Domain.Entities.Transport;
using Market.Domain.Enums;

namespace Market.Domain.Entities.Documents;

/// <summary>
/// Represents one version of a CMR document and its review.
/// </summary>
public class CmrDocumentEntity : BaseEntity
{
    public int TransportOrderId { get; set; }

    public int VersionNumber { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public string StorageKey { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public int UploadedByUserId { get; set; }

    public DateTime UploadedAtUtc { get; set; }

    public CmrReviewStatus ReviewStatus { get; set; } = CmrReviewStatus.PendingReview;

    public int? ReviewedByUserId { get; set; }

    public DateTime? ReviewedAtUtc { get; set; }

    public string? RejectionReason { get; set; }

    public TransportOrderEntity TransportOrder { get; set; } = null!;

    public MarketUserEntity UploadedByUser { get; set; } = null!;

    public MarketUserEntity? ReviewedByUser { get; set; }

    public IReadOnlyCollection<NotificationEntity> Notifications
    {
        get;
        private set;
    } = new List<NotificationEntity>();

    public static class Constraints
    {
        public const int OriginalFileNameMaxLength = 255;
        public const int StorageKeyMaxLength = 500;
        public const int ContentTypeMaxLength = 100;
        public const int RejectionReasonMaxLength = 1000;
        public const long MaxFileSizeBytes = 10 * 1024 * 1024;
        public const int MinimumVersionNumber = 1;
    }
}
