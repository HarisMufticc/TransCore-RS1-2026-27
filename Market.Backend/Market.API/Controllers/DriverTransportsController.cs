using Market.Application.Modules.DriverTransports.Commands.Complete;
using Market.Application.Modules.DriverTransports.Commands.Start;
using Market.Application.Modules.DriverTransports.Queries.GetById;
using Market.Application.Modules.DriverTransports.Queries.GetRoute;
using Market.Application.Modules.DriverTransports.Queries.List;
using Market.Application.Modules.TransportOrders.Queries.CalculateRoute;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("api/driver-transports")]
[Authorize(Policy = PolicyNames.Driver)]
public sealed class DriverTransportsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public Task<PageResult<ListDriverTransportsQueryDto>> List(
        [FromQuery] ListDriverTransportsQuery query, CancellationToken ct)
        => sender.Send(query, ct);

    [HttpGet("{id:int}")]
    public Task<GetDriverTransportByIdResponse> GetById(int id, CancellationToken ct)
        => sender.Send(new GetDriverTransportByIdQuery { Id = id }, ct);

    [HttpGet("{id:int}/route")]
    public Task<CalculateTransportRouteQueryDto> GetRoute(int id, CancellationToken ct)
        => sender.Send(new GetDriverTransportRouteQuery { Id = id }, ct);

    [HttpPost("{id:int}/start")]
    public async Task<IActionResult> Start(int id, CancellationToken ct)
    {
        await sender.Send(new StartDriverTransportCommand { Id = id }, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(
        int id, [FromBody] CompleteDriverTransportCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }
}
