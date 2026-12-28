using Market.Application.Modules.TransportOrders.Queries.CalculateRoute;
using Market.Application.Modules.TransportOrders.Commands.Create;
using Market.Application.Modules.TransportOrders.Commands.Update;
using Market.Application.Modules.TransportOrders.Commands.Cancel;
using Market.Application.Modules.TransportOrders.Commands.Close;
using Market.Application.Modules.TransportOrders.Commands.Plan;
using Market.Application.Modules.TransportOrders.Commands.Assign;
using Market.Application.Modules.TransportOrders.Queries.Document;
using Market.Application.Modules.TransportOrders.Queries.FinancialSummary;
using Market.Application.Modules.TransportOrders.Queries.GetById;
using Market.Application.Modules.TransportOrders.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("api/transport-orders")]
[Authorize(Policy = PolicyNames.TransportManagement)]
public sealed class TransportOrdersController(ISender sender)
    : ControllerBase
{
    [HttpPost("route")]
    public Task<CalculateTransportRouteQueryDto> CalculateRoute(
        [FromBody] CalculateTransportRouteQuery query,
        CancellationToken ct)
        => sender.Send(query, ct);

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateTransportOrderCommand command,
        CancellationToken ct)
    {
        var id = await sender.Send(command, ct);

        return CreatedAtAction(
            nameof(GetById), new { id }, new { id });
    }

    [HttpGet]
    public Task<PageResult<ListTransportOrdersQueryDto>> List(
        [FromQuery] ListTransportOrdersQuery query,
        CancellationToken ct)
        => sender.Send(query, ct);

    [HttpGet("{id:int}/pdf")]
    [Produces("application/pdf")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> DownloadPdf(int id, CancellationToken ct)
    {
        var pdf = await sender.Send(new GetTransportOrderDocumentQuery(id, QrOnly: false), ct);
        return File(pdf, "application/pdf", $"transportni-nalog-{id}.pdf");
    }

    [HttpGet("{id:int}/qr-code")]
    [Produces("image/png")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> GetQrCode(int id, CancellationToken ct)
    {
        var png = await sender.Send(new GetTransportOrderDocumentQuery(id, QrOnly: true), ct);
        return File(png, "image/png");
    }

    [HttpGet("{id:int}/financial-summary")]
    public Task<GetTransportOrderFinancialSummaryQueryDto> GetFinancialSummary(
        int id,
        CancellationToken ct)
        => sender.Send(new GetTransportOrderFinancialSummaryQuery { Id = id }, ct);

    [HttpGet("{id:int}")]
    public Task<GetTransportOrderByIdQueryDto> GetById(
        int id,
        CancellationToken ct)
        => sender.Send(
            new GetTransportOrderByIdQuery { Id = id }, ct);

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateTransportOrderCommand command,
        CancellationToken ct)
    {
        command.Id = id;

        await sender.Send(command, ct);

        return NoContent();
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        await sender.Send(new CancelTransportOrderCommand { Id = id }, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/close")]
    public async Task<IActionResult> Close(int id, CancellationToken ct)
    {
        await sender.Send(new CloseTransportOrderCommand { Id = id }, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/plan")]
    public async Task<IActionResult> Plan(int id, CancellationToken ct)
    {
        await sender.Send(
            new PlanTransportOrderCommand { Id = id }, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/assign")]
    public async Task<IActionResult> Assign(
        int id, [FromBody] AssignTransportOrderCommand command,
        CancellationToken ct)
    {
        command.Id = id;

        await sender.Send(command, ct);

        return NoContent();
    }
}
