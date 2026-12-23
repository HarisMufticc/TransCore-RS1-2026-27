using Market.Application.Modules.Dashboard.Queries.Get;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Policy = PolicyNames.TransportManagement)]
public sealed class DashboardController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public Task<GetDashboardResponse> Get(CancellationToken ct)
        => sender.Send(new GetDashboardQuery(), ct);
}
