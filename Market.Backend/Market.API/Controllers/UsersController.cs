using Market.Application.Modules.Users.Commands.ChangeRole;
using Market.Application.Modules.Users.Commands.Create;
using Market.Application.Modules.Users.Commands.LinkDriver;
using Market.Application.Modules.Users.Commands.SetEnabled;
using Market.Application.Modules.Users.Commands.Update;
using Market.Application.Modules.Users.Queries.LinkableDrivers;
using Market.Application.Modules.Users.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// Exposes employee account management to the company owner.
/// Business rules and persistence remain in the application handlers.
/// </summary>
[ApiController]
[Route("api/users")]
[Authorize(Policy = PolicyNames.Owner)]
public sealed class UsersController(ISender sender) : ControllerBase
{
    [HttpGet]
    public Task<PageResult<ListUsersQueryDto>> List(
        [FromQuery] ListUsersQuery query, CancellationToken ct)
        => sender.Send(query, ct);

    [HttpGet("linkable-drivers")]
    public Task<List<ListLinkableDriversQueryDto>> ListLinkableDrivers(CancellationToken ct)
        => sender.Send(new ListLinkableDriversQuery(), ct);

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpPut("{id:int}/role")]
    public async Task<IActionResult> ChangeRole(int id, [FromBody] ChangeUserRoleCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpPut("{id:int}/enabled")]
    public async Task<IActionResult> SetEnabled(int id, [FromBody] SetUserEnabledCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpPut("{id:int}/driver")]
    public async Task<IActionResult> LinkDriver(int id, [FromBody] LinkDriverCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }
}
