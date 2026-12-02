using Market.Domain.Common;
using Market.Domain.Entities.Identity;
using Market.Domain.Enums;

namespace Market.Domain.Entities.Transport;

/// <summary>
/// Records a transport status change and its author.
/// </summary>
public class TransportStatusHistoryEntity : BaseEntity
{
    public int TransportOrderId { get; set; }

    public TransportOrderStatus? PreviousStatus { get; set; }

    public TransportOrderStatus NewStatus { get; set; }

    public int ChangedByUserId { get; set; }

    public DateTime ChangedAtUtc { get; set; }

    public string? Note { get; set; }

    public TransportOrderEntity TransportOrder { get; set; } = null!;

    public MarketUserEntity ChangedByUser { get; set; } = null!;

    public static class Constraints
    {
        public const int NoteMaxLength = 500;
    }
}
