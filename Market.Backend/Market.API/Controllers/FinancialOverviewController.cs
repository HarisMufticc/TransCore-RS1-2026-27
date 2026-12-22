using Market.Application.Modules.FinancialOverview.Queries.GetById;
using Market.Application.Modules.FinancialOverview.Queries.List;
using Market.Application.Modules.FinancialOverview.Queries.Report;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("api/financial-overview")]
[Authorize(Policy = PolicyNames.TransportManagement)]
public sealed class FinancialOverviewController(ISender sender) : ControllerBase
{
    [HttpGet("pdf")]
    [Produces("application/pdf")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> SummaryPdf(
        [FromQuery] DateOnly dateFrom, [FromQuery] DateOnly dateTo, [FromQuery] int? clientId, CancellationToken ct)
    {
        var pdf = await sender.Send(new GetFinancialReportQuery
        {
            DateFrom = dateFrom, DateTo = dateTo, ClientId = clientId
        }, ct);
        return File(pdf, "application/pdf", $"finansijski-pregled-{dateFrom:yyyyMMdd}-{dateTo:yyyyMMdd}.pdf");
    }

    [HttpGet("{id:int}/pdf")]
    [Produces("application/pdf")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> OrderPdf(
        int id, [FromQuery] DateOnly dateFrom, [FromQuery] DateOnly dateTo, CancellationToken ct)
    {
        var pdf = await sender.Send(new GetFinancialReportQuery
        {
            TransportOrderId = id, DateFrom = dateFrom, DateTo = dateTo
        }, ct);
        return File(pdf, "application/pdf", $"finansije-naloga-{id}-{dateFrom:yyyyMMdd}-{dateTo:yyyyMMdd}.pdf");
    }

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
