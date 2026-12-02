using Market.Domain.Common;
using Market.Domain.Entities.Documents;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;
using Market.Domain.Enums;

namespace Market.Domain.Entities.Transport;

/// <summary>
/// Represents a transport order with an agreed price in BAM.
/// </summary>
public class TransportOrderEntity : BaseEntity
{
    public int ClientId { get; set; }

    public int? DriverId { get; set; }

    public int? VehicleId { get; set; }

    public string CargoDescription { get; set; } = string.Empty;

    public string LoadingAddress { get; set; } = string.Empty;

    public string UnloadingAddress { get; set; } = string.Empty;

    public decimal? LoadingLatitude { get; set; }

    public decimal? LoadingLongitude { get; set; }

    public decimal? UnloadingLatitude { get; set; }

    public decimal? UnloadingLongitude { get; set; }

    public decimal? RouteDistanceKm { get; set; }

    public DateTime PlannedStartAtUtc { get; set; }

    public DateTime PlannedEndAtUtc { get; set; }

    public DateTime? ActualStartAtUtc { get; set; }

    public DateTime? ActualEndAtUtc { get; set; }

    public int? EndingMileageKm { get; set; }

    public decimal AgreedPrice { get; set; }

    public TransportOrderStatus Status { get; set; } = TransportOrderStatus.Draft;

    public string? Notes { get; set; }

    public int CreatedByUserId { get; set; }

    public ClientEntity Client { get; set; } = null!;

    public DriverEntity? Driver { get; set; }

    public VehicleEntity? Vehicle { get; set; }

    public MarketUserEntity CreatedByUser { get; set; } = null!;

    public IReadOnlyCollection<TransportStatusHistoryEntity> StatusHistories
    {
        get;
        private set;
    } = new List<TransportStatusHistoryEntity>();

    public IReadOnlyCollection<TransportAssignmentHistoryEntity> AssignmentHistories
    {
        get;
        private set;
    } = new List<TransportAssignmentHistoryEntity>();

    public IReadOnlyCollection<CmrDocumentEntity> CmrDocuments
    {
        get;
        private set;
    } = new List<CmrDocumentEntity>();

    public IReadOnlyCollection<TransportExpenseEntity> Expenses
    {
        get;
        private set;
    } = new List<TransportExpenseEntity>();

    public static class Constraints
    {
        public const int CargoDescriptionMaxLength = 500;
        public const int LoadingAddressMaxLength = 250;
        public const int UnloadingAddressMaxLength = 250;
        public const int NotesMaxLength = 500;
        public const int CoordinatePrecision = 9;
        public const int CoordinateScale = 6;
        public const int DistancePrecision = 10;
        public const int DistanceScale = 2;
        public const int MoneyPrecision = 18;
        public const int MoneyScale = 2;
    }
}
