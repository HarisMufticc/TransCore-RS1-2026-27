using Market.Application.Modules.FinancialOverview.Queries.GetById;
using Market.Application.Modules.FinancialOverview.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("api/financial-overview")]
[Authorize(Policy = PolicyNames.TransportManagement)]
public sealed class FinancialOverviewController(ISender sender) : ControllerBase
{
    [HttpGet]
    public Task<ListFinancialOverviewResponse> List(
        [FromQuery] ListFinancialOverviewQuery query, CancellationToken ct)
        => sender.Send(query, ct);

    [HttpGet("{id:int}")]
    public Task<GetFinancialOverviewResponse> GetById(
        int id, [FromQuery] GetFinancialOverviewQuery query, CancellationToken ct)
    {
        query.TransportOrderId = id;
        return sender.Send(query, ct);
    }
}
