using Market.Domain.Enums;

namespace Market.Application.Modules.TransportOrders.Common;

public static class TransportOrderStatusRules
{
    public static bool CanTransition(
        TransportOrderStatus currentStatus,
        TransportOrderStatus newStatus) =>
        currentStatus switch
        {
            TransportOrderStatus.Draft => newStatus is TransportOrderStatus.Planned or TransportOrderStatus.Cancelled,
            TransportOrderStatus.Planned => newStatus is TransportOrderStatus.Assigned or TransportOrderStatus.Cancelled,
            TransportOrderStatus.Assigned => newStatus is TransportOrderStatus.InProgress or TransportOrderStatus.Cancelled,
            TransportOrderStatus.InProgress => newStatus == TransportOrderStatus.Completed,
            TransportOrderStatus.Completed => newStatus == TransportOrderStatus.Closed,
            _ => false
        };
}
