using Market.Application.Modules.Vehicles.Commands.Create;
using Market.Application.Modules.Vehicles.Commands.Update;
using Market.Application.Modules.Vehicles.Commands.Delete;
using Market.Application.Modules.Vehicles.Queries.List;
using Market.Application.Modules.Vehicles.Queries.GetById;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("api/vehicles")]
[Authorize(Policy = PolicyNames.TransportManagement)]
public sealed class VehiclesController(ISender sender) : ControllerBase
{
    [HttpGet]
    public Task<PageResult<ListVehiclesQueryDto>> List([FromQuery] ListVehiclesQuery query, CancellationToken ct)
        => sender.Send(query, ct);

    [HttpGet("{id:int}")]
    public Task<GetVehicleByIdQueryDto> GetById(int id, CancellationToken ct)
        => sender.Send(new GetVehicleByIdQuery { Id = id }, ct);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVehicleCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateVehicleCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteVehicleCommand { Id = id }, ct);
        return NoContent();
    }
}
