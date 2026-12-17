namespace Market.Application.Modules.TransportExpenses.Commands.Create;

public sealed class CreateTransportExpenseCommand : IRequest<int>
{
    [JsonIgnore]
    public int TransportOrderId { get; set; }

    public int ExpenseCategoryId { get; init; }
    public decimal? Amount { get; init; }
    public DateOnly ExpenseDate { get; init; }
    public string Description { get; init; } = string.Empty;
}
