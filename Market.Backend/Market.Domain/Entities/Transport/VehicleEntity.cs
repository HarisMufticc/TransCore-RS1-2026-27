using Market.Domain.Common;
using Market.Domain.Entities.Notifications;

namespace Market.Domain.Entities.Transport;

/// <summary>
/// Represents a vehicle and its registration expiry date.
/// </summary>
public class VehicleEntity : BaseEntity
{
    public string RegistrationPlate { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public DateOnly RegistrationExpiryDate { get; set; }

    public bool IsEnabled { get; set; } = true;

    public IReadOnlyCollection<TransportOrderEntity> TransportOrders
    {
        get;
        private set;
    } = new List<TransportOrderEntity>();

    public IReadOnlyCollection<TransportAssignmentHistoryEntity> AssignmentHistories
    {
        get;
        private set;
    } = new List<TransportAssignmentHistoryEntity>();

    public IReadOnlyCollection<NotificationEntity> Notifications
    {
        get;
        private set;
    } = new List<NotificationEntity>();

    public static class Constraints
    {
        public const int RegistrationPlateMaxLength = 20;
        public const int BrandMaxLength = 50;
        public const int ModelMaxLength = 50;
    }
}
