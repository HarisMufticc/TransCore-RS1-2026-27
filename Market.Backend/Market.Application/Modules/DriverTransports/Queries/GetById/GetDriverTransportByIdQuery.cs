using MediatR;

namespace Market.Application.Modules.DriverTransports.Queries.GetById;

public class GetDriverTransportByIdQuery
    : IRequest<GetDriverTransportByIdResponse>
{
    public int Id { get; set; }
}