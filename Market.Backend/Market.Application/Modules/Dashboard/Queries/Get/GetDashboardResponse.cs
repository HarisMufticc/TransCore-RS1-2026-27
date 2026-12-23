using Market.Domain.Enums;

namespace Market.Application.Modules.Dashboard.Queries.Get;

public sealed record GetDashboardResponse(
    int TotalOrders,
    IReadOnlyList<OrderStatusCountDto> StatusCounts,
    IReadOnlyList<UpcomingDepartureDto> UpcomingDepartures,
    IReadOnlyList<RegistrationWarningDto> RegistrationWarnings,
    IReadOnlyList<CmrWarningDto> CmrWarnings);

public sealed record OrderStatusCountDto(TransportOrderStatus Status, int Count);

public sealed record UpcomingDepartureDto(
    int TransportOrderId, TransportOrderStatus Status, DateTime PlannedStartAtUtc,
    string ClientName, string LoadingAddress, string UnloadingAddress,
    int? DriverId, string? DriverFullName, int? VehicleId, string? VehicleRegistrationPlate);

public sealed record RegistrationWarningDto(
    int VehicleId, string RegistrationPlate, string Brand, string Model, DateOnly RegistrationExpiryDate);

public sealed record CmrWarningDto(
    int TransportOrderId, string ClientName, CmrReviewStatus? LatestCmrReviewStatus);
