using Market.Application.Modules.TransportOrders.Common;
using Market.Domain.Enums;

namespace Market.Tests.TransportOrderTests.UnitTests;

public class TransportOrderStatusUnitTests
{
    public static IEnumerable<object[]> StatusPairs()
    {
        // Rows and columns: Draft, Planned, Assigned, InProgress, Completed, Closed, Cancelled.
        string[] expected =
        [
            "0100001",
            "0010001",
            "0001001",
            "0000100",
            "0000010",
            "0000000",
            "0000000"
        ];

        for (var from = 0; from < expected.Length; from++)
        {
            for (var to = 0; to < expected[from].Length; to++)
            {
                yield return new object[]
                {
                    (TransportOrderStatus)from, (TransportOrderStatus)to, expected[from][to] == '1'
                };
            }
        }
    }

    [Theory]
    [MemberData(nameof(StatusPairs))]
    public void CanTransition_AllStatusPairs_ReturnsExpectedResult(
        TransportOrderStatus currentStatus, TransportOrderStatus newStatus, bool expected)
    {
        var actual = TransportOrderStatusRules.CanTransition(currentStatus, newStatus);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(99, 6)]
    [InlineData(0, -1)]
    [InlineData(2, 99)]
    [InlineData(99, 99)]
    public void CanTransition_UnknownStatus_ReturnsFalse(int from, int to)
    {
        var actual = TransportOrderStatusRules.CanTransition(
            (TransportOrderStatus)from, (TransportOrderStatus)to);

        Assert.False(actual);
    }
}
