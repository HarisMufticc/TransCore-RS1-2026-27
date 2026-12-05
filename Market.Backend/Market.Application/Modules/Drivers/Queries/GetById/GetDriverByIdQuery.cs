namespace Market.Application.Modules.Drivers.Queries.GetById;

public sealed class GetDriverByIdQuery
    : IRequest<GetDriverByIdQueryDto>
{
    public int Id { get; init; }
}