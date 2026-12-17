using Market.Application.Modules.TransportOrders.Queries.FinancialSummary;

namespace Market.Application.Modules.FinancialOverview.Common;

public sealed record FinancialOrderDto(
    int TransportOrderId, int ClientId, string ClientName, DateTime PlannedStartAtUtc,
    string LoadingAddress, string UnloadingAddress, decimal AgreedPrice, decimal TotalExpenses)
    : GetTransportOrderFinancialSummaryQueryDto(TransportOrderId, AgreedPrice, TotalExpenses);
