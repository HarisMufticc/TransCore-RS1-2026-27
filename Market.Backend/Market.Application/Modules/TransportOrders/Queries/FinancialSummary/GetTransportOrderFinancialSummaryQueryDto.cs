namespace Market.Application.Modules.TransportOrders.Queries.FinancialSummary;

public record GetTransportOrderFinancialSummaryQueryDto(
    int TransportOrderId, decimal AgreedPrice, decimal TotalExpenses)
{
    public decimal FinancialResult => AgreedPrice - TotalExpenses;
    public string Currency => "BAM";
}
