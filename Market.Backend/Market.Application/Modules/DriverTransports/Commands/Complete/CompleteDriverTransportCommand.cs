namespace Market.Application.Modules.DriverTransports.Commands.Complete;

public sealed class CompleteDriverTransportCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }

    public int? EndingMileageKm { get; init; }
}
