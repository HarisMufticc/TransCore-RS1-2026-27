using Market.Application.Modules.TransportOrders.Common;
using Market.Domain.Enums;

namespace Market.Tests.TransportOrderTests.UnitTests;

public class TransportOrderClosureUnitTests
{
    [Fact]
    public void CompletedOrderWithAcceptedCmr_CanClose()
    {
        var reason = TransportOrderClosureRules.GetBlockReason(
            TransportOrderStatus.Completed, CmrReviewStatus.Accepted);

        Assert.Null(reason);
    }

    [Theory]
    [InlineData(null, "nije dostavljen")]
    [InlineData(CmrReviewStatus.PendingReview, "čeka pregled")]
    [InlineData(CmrReviewStatus.Rejected, "odbijena")]
    [InlineData((CmrReviewStatus)99, "prihvaćen")]
    public void MissingOrUnacceptedCmr_BlocksClosure(CmrReviewStatus? status, string expected)
    {
        var reason = TransportOrderClosureRules.GetBlockReason(TransportOrderStatus.Completed, status);

        Assert.Contains(expected, reason);
    }

    [Theory]
    [InlineData(TransportOrderStatus.Draft)]
    [InlineData(TransportOrderStatus.Planned)]
    [InlineData(TransportOrderStatus.Assigned)]
    [InlineData(TransportOrderStatus.InProgress)]
    [InlineData(TransportOrderStatus.Closed)]
    [InlineData(TransportOrderStatus.Cancelled)]
    public void NonCompletedOrder_CannotCloseEvenWithAcceptedCmr(TransportOrderStatus status)
    {
        var reason = TransportOrderClosureRules.GetBlockReason(status, CmrReviewStatus.Accepted);

        Assert.False(string.IsNullOrWhiteSpace(reason));
    }
}
