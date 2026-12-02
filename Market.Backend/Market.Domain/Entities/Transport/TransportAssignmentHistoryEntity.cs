using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Transport;

/// <summary>
/// Records a confirmed driver and vehicle assignment.
/// </summary>
public class TransportAssignmentHistoryEntity : BaseEntity
{
    public int TransportOrderId { get; set; }

    public int DriverId { get; set; }

    public int VehicleId { get; set; }

    public int AssignedByUserId { get; set; }

    public DateTime AssignedAtUtc { get; set; }

    public string? Note { get; set; }

    public TransportOrderEntity TransportOrder { get; set; } = null!;

    public DriverEntity Driver { get; set; } = null!;

    public VehicleEntity Vehicle { get; set; } = null!;

    public MarketUserEntity AssignedByUser { get; set; } = null!;

    public static class Constraints
    {
        public const int NoteMaxLength = 500;
    }
}
