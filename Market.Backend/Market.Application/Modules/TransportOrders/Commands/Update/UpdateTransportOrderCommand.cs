namespace Market.Application.Modules.TransportOrders.Commands.Update;

public sealed class UpdateTransportOrderCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }

    public int ClientId { get; init; }

    public string CargoDescription { get; init; } = string.Empty;

    public string LoadingAddress { get; init; } = string.Empty;

    public string UnloadingAddress { get; init; } = string.Empty;

    public decimal? LoadingLatitude { get; init; }

    public decimal? LoadingLongitude { get; init; }

    public decimal? UnloadingLatitude { get; init; }

    public decimal? UnloadingLongitude { get; init; }

    public DateTime PlannedStartAtUtc { get; init; }

    public DateTime PlannedEndAtUtc { get; init; }

    public decimal? AgreedPrice { get; init; }

    public string? Notes { get; init; }
}