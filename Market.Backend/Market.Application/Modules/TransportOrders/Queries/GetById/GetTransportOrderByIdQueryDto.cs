using Market.Domain.Enums;

using Market.Application.Modules.TransportOrders.Common;

namespace Market.Application.Modules.TransportOrders.Queries.GetById;

public sealed class GetTransportOrderByIdQueryDto
{
    public int Id { get; init; }

    public int ClientId { get; init; }

    public string ClientName { get; init; } = string.Empty;

    public int? DriverId { get; init; }

    public string? DriverFullName { get; init; }

    public int? VehicleId { get; init; }

    public string? VehicleRegistrationPlate { get; init; }

    public string? VehicleBrand { get; init; }

    public string? VehicleModel { get; init; }

    public string CargoDescription { get; init; } = string.Empty;

    public string LoadingAddress { get; init; } = string.Empty;

    public string UnloadingAddress { get; init; } = string.Empty;

    public decimal? LoadingLatitude { get; init; }

    public decimal? LoadingLongitude { get; init; }

    public decimal? UnloadingLatitude { get; init; }

    public decimal? UnloadingLongitude { get; init; }

    public decimal? RouteDistanceKm { get; init; }

    public DateTime PlannedStartAtUtc { get; init; }

    public DateTime PlannedEndAtUtc { get; init; }

    public decimal AgreedPrice { get; init; }

    public TransportOrderStatus Status { get; init; }

    public CmrReviewStatus? LatestCmrReviewStatus { get; init; }
    public string? ClosureBlockReason => TransportOrderClosureRules.GetBlockReason(Status, LatestCmrReviewStatus);
    public bool CanClose => ClosureBlockReason is null;
    public int? CancelledByUserId { get; init; }
    public DateTime? CancelledAtUtc { get; init; }

    public int? ClosedByUserId { get; init; }
    public DateTime? ClosedAtUtc { get; init; }

    public string? Notes { get; init; }

    public int CreatedByUserId { get; init; }

    public DateTime CreatedAtUtc { get; init; }
}
