namespace Market.Application.Modules.Clients.Queries.GetById;

public sealed class GetClientByIdQuery
    : IRequest<GetClientByIdQueryDto>
{
    public int Id { get; init; }
}