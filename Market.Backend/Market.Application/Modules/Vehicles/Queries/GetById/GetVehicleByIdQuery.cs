namespace Market.Application.Modules.Vehicles.Queries.GetById;

public sealed class GetVehicleByIdQuery
    : IRequest<GetVehicleByIdQueryDto>
{
    public int Id { get; init; }
}
