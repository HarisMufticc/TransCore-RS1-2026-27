using Market.Application.Modules.Clients.Commands.Create;
using Market.Application.Modules.Clients.Commands.Update;
using Market.Application.Modules.Clients.Commands.Delete;
using Market.Application.Modules.Clients.Queries.List;
using Market.Application.Modules.Clients.Queries.GetById;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("api/clients")]
[Authorize(Policy = PolicyNames.TransportManagement)]
public sealed class ClientsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public Task<PageResult<ListClientsQueryDto>> List([FromQuery] ListClientsQuery query, CancellationToken ct)
        => sender.Send(query, ct);

    [HttpGet("{id:int}")]
    public Task<GetClientByIdQueryDto> GetById(int id, CancellationToken ct)
        => sender.Send(new GetClientByIdQuery { Id = id }, ct);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateClientCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateClientCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteClientCommand { Id = id }, ct);
        return NoContent();
    }
}
