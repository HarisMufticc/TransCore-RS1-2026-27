using Market.Application.Modules.Settings.Commands.UpdateCompany;
using Market.Application.Modules.Settings.Commands.UpdateTheme;
using Market.Application.Modules.Settings.Queries.Company;
using Market.Application.Modules.Settings.Queries.Theme;
using Market.Domain.Enums;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("api/settings")]
[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class SettingsController(ISender sender) : ControllerBase
{
    [HttpGet("company")]
    public Task<CompanySettingsDto> GetCompany(CancellationToken ct)
        => sender.Send(new GetCompanySettingsQuery(), ct);

    [HttpPut("company")]
    [Authorize(Policy = PolicyNames.Owner)]
    public async Task<IActionResult> UpdateCompany(UpdateCompanySettingsCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpGet("theme")]
    public Task<ThemeDto> GetTheme(CancellationToken ct)
        => sender.Send(new GetThemeQuery(), ct);

    [HttpPut("theme")]
    public async Task<IActionResult> UpdateTheme(UpdateThemeCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpPost("theme/reset")]
    public async Task<IActionResult> ResetTheme(CancellationToken ct)
    {
        await sender.Send(new UpdateThemeCommand(ThemeType.Light), ct);
        return NoContent();
    }
}
