using Market.Domain.Enums;

namespace Market.Application.Modules.TransportOrders.Queries.List;

public sealed class ListTransportOrdersQueryDto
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

    public DateTime PlannedStartAtUtc { get; init; }

    public DateTime PlannedEndAtUtc { get; init; }

    public decimal? RouteDistanceKm { get; init; }

    public decimal AgreedPrice { get; init; }

    public TransportOrderStatus Status { get; init; }

    public DateTime CreatedAtUtc { get; init; }
}