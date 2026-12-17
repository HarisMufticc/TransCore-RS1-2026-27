using Market.Application.Modules.TransportExpenses.Commands.Create;
using Market.Application.Modules.TransportExpenses.Commands.Delete;
using Market.Application.Modules.TransportExpenses.Commands.Update;
using Market.Application.Modules.TransportExpenses.Common;
using Market.Application.Modules.TransportExpenses.Queries.Categories;
using Market.Application.Modules.TransportExpenses.Queries.GetById;
using Market.Application.Modules.TransportExpenses.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("api/transport-orders/{id:int}/expenses")]
[Authorize(Policy = PolicyNames.TransportManagement)]
public sealed class TransportExpensesController(ISender sender) : ControllerBase
{
    [HttpGet("~/api/expense-categories")]
    public Task<List<ExpenseCategoryDto>> Categories(CancellationToken ct)
        => sender.Send(new ListExpenseCategoriesQuery(), ct);

    [HttpGet]
    public Task<ListTransportExpensesResponse> List(
        int id, [FromQuery] ListTransportExpensesQuery query, CancellationToken ct)
    {
        query.TransportOrderId = id;
        return sender.Send(query, ct);
    }

    [HttpGet("{expenseId:int}")]
    public Task<TransportExpenseDto> GetById(int id, int expenseId, CancellationToken ct)
        => sender.Send(new GetTransportExpenseByIdQuery { TransportOrderId = id, ExpenseId = expenseId }, ct);

    [HttpPost]
    public async Task<IActionResult> Create(int id, [FromBody] CreateTransportExpenseCommand command, CancellationToken ct)
    {
        command.TransportOrderId = id;
        var expenseId = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id, expenseId }, new { id = expenseId });
    }

    [HttpPut("{expenseId:int}")]
    public async Task<IActionResult> Update(
        int id, int expenseId, [FromBody] UpdateTransportExpenseCommand command, CancellationToken ct)
    {
        command.TransportOrderId = id;
        command.ExpenseId = expenseId;
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpDelete("{expenseId:int}")]
    public async Task<IActionResult> Delete(int id, int expenseId, CancellationToken ct)
    {
        await sender.Send(new DeleteTransportExpenseCommand { TransportOrderId = id, ExpenseId = expenseId }, ct);
        return NoContent();
    }
}
