namespace Market.Application.Modules.Clients.Commands.Delete;

public sealed class DeleteClientCommand : IRequest<Unit>
{
    public int Id { get; init; }
}
