namespace Market.Application.Modules.TransportExpenses.Common;

public sealed class TransportExpenseDto
{
    public int Id { get; init; }
    public int TransportOrderId { get; init; }
    public int ExpenseCategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency => "BAM";
    public DateOnly ExpenseDate { get; init; }
    public string Description { get; init; } = string.Empty;
    public int RecordedByUserId { get; init; }
}
