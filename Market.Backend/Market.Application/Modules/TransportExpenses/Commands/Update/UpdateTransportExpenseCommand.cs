namespace Market.Application.Modules.TransportExpenses.Commands.Update;

public sealed class UpdateTransportExpenseCommand : IRequest
{
    [JsonIgnore]
    public int TransportOrderId { get; set; }

    [JsonIgnore]
    public int ExpenseId { get; set; }

    public int ExpenseCategoryId { get; init; }
    public decimal? Amount { get; init; }
    public DateOnly ExpenseDate { get; init; }
    public string Description { get; init; } = string.Empty;
}
