using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Transport;

/// <summary>
/// Represents a driver profile with an optional user account.
/// </summary>
public class DriverEntity : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public string? DrivingLicenseNumber { get; set; }

    public bool IsEnabled { get; set; } = true;

    public int? UserId { get; set; }

    public MarketUserEntity? User { get; set; }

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

    public static class Constraints
    {
        public const int FirstNameMaxLength = 100;
        public const int LastNameMaxLength = 100;
        public const int PhoneNumberMaxLength = 30;
        public const int DrivingLicenseNumberMaxLength = 50;
    }
}
