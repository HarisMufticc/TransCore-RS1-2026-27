using Market.Application.Modules.Drivers.Commands.Create;
using Market.Application.Modules.Drivers.Commands.Update;
using Market.Application.Modules.Drivers.Commands.Delete;
using Market.Application.Modules.Drivers.Queries.List;
using Market.Application.Modules.Drivers.Queries.GetById;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("api/drivers")]
[Authorize(Policy = PolicyNames.TransportManagement)]
public sealed class DriversController(ISender sender) : ControllerBase
{
    [HttpGet]
    public Task<PageResult<ListDriversQueryDto>> List([FromQuery] ListDriversQuery query, CancellationToken ct)
        => sender.Send(query, ct);

    [HttpGet("{id:int}")]
    public Task<GetDriverByIdQueryDto> GetById(int id, CancellationToken ct)
        => sender.Send(new GetDriverByIdQuery { Id = id }, ct);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDriverCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDriverCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteDriverCommand { Id = id }, ct);
        return NoContent();
    }
}
