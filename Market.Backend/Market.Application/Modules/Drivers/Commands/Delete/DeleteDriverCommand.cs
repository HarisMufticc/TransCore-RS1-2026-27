namespace Market.Application.Modules.Drivers.Commands.Delete;

public sealed class DeleteDriverCommand : IRequest<Unit>
{
    public int Id { get; init; }
}
