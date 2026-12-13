namespace Market.Application.Modules.DriverTransports.Commands.Start;

public sealed class StartDriverTransportCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; init; }
}
