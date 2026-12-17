namespace Market.Application.Modules.TransportExpenses.Commands.Delete;

public sealed class DeleteTransportExpenseCommand : IRequest
{
    [JsonIgnore]
    public int TransportOrderId { get; set; }

    [JsonIgnore]
    public int ExpenseId { get; set; }
}
