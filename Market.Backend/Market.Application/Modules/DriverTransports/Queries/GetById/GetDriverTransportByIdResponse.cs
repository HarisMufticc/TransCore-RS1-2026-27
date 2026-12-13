using Market.Domain.Enums;

namespace Market.Application.Modules.DriverTransports.Queries.GetById;

public sealed class GetDriverTransportByIdResponse
{
    public int Id { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public string CargoDescription { get; init; } = string.Empty;
    public string LoadingAddress { get; init; } = string.Empty;
    public string UnloadingAddress { get; init; } = string.Empty;
    public decimal? LoadingLatitude { get; init; }
    public decimal? LoadingLongitude { get; init; }
    public decimal? UnloadingLatitude { get; init; }
    public decimal? UnloadingLongitude { get; init; }
    public string? VehicleRegistrationPlate { get; init; }
    public string? VehicleBrand { get; init; }
    public string? VehicleModel { get; init; }
    public TransportOrderStatus Status { get; init; }
    public DateTime PlannedStartAtUtc { get; init; }
    public DateTime PlannedEndAtUtc { get; init; }
    public DateTime? ActualStartAtUtc { get; init; }
    public DateTime? ActualEndAtUtc { get; init; }
    public decimal? RouteDistanceKm { get; init; }
    public int? EndingMileageKm { get; init; }
}
