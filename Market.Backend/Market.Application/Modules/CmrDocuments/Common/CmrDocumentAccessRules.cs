using Market.Application.Modules.DriverTransports.Common;
using Market.Domain.Entities.Documents;
using Market.Domain.Entities.Transport;
using Market.Domain.Enums;

namespace Market.Application.Modules.CmrDocuments.Common;

/// <summary>
/// Defines access and submission rules for CMR documents.
/// </summary>
public static class CmrDocumentAccessRules
{
    public static void EnsureDispatcher(IAppCurrentUser currentUser)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Korisnik nije autentifikovan.");

        if (!currentUser.IsDispatcher)
            throw new MarketForbiddenException("Samo dispečer može odlučivati o CMR dokumentaciji.");
    }

    // Call within the same serializable transaction as the decision.
    public static async Task<CmrDocumentEntity> GetDocumentForReviewAsync(
        IAppDbContext ctx, IAppCurrentUser currentUser, int orderId, int documentId, CancellationToken ct)
    {
        EnsureDispatcher(currentUser);

        var result = await ctx.CmrDocuments
            .Where(x => !x.IsDeleted && !x.TransportOrder.IsDeleted &&
                x.TransportOrderId == orderId && x.Id == documentId)
            .Select(x => new { Document = x, x.TransportOrder.Status })
            .SingleOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("CMR dokument nije pronađen.");

        if (result.Status != TransportOrderStatus.Completed)
            throw new MarketConflictException("Pregled je moguć samo za izvršen transport.");

        if (await ctx.CmrDocuments.AnyAsync(x => !x.IsDeleted &&
            x.TransportOrderId == orderId && x.VersionNumber > result.Document.VersionNumber, ct))
            throw new MarketConflictException("Pregledati se može samo najnovija verzija CMR dokumenta.");

        if (result.Document.ReviewStatus != CmrReviewStatus.PendingReview)
            throw new MarketConflictException("Odluka o ovom CMR dokumentu je već donesena.");

        return result.Document;
    }

    /// <summary>
    /// Returns transport orders accessible to the current user.
    /// Owners and dispatchers can access all non-deleted orders,
    /// while drivers can access only their assigned orders.
    /// </summary>
    public static async Task<IQueryable<TransportOrderEntity>>
        GetAccessibleOrdersAsync(
            IAppDbContext ctx,
            IAppCurrentUser currentUser,
            CancellationToken ct)
    {
        // Ensure that the current user is authenticated.
        if (currentUser.UserId is null)
        {
            throw new MarketUnauthorizedException(
                "Korisnik nije autentifikovan.");
        }

        // Owners and dispatchers can access all active records.
        if (currentUser.IsOwner || currentUser.IsDispatcher)
        {
            return ctx.TransportOrders
                .Where(x => !x.IsDeleted);
        }

        // Reuse existing driver access rules.
        if (currentUser.IsDriver)
        {
            var driverId =
                await DriverTransportAccessRules
                    .GetActiveDriverIdAsync(
                        ctx, currentUser, ct);

            return DriverTransportAccessRules
                .GetAccessibleOrders(ctx, driverId);
        }

        throw new MarketForbiddenException(
            "Nemate ovlaštenje za pristup CMR dokumentaciji.");
    }

    /// <summary>
    /// Resolves the transport order for a CMR submission.
    /// Only the assigned driver of a completed transport
    /// order is allowed to submit documentation.
    /// </summary>
    public static async Task<TransportOrderEntity>
        GetOrderForUploadAsync(
            IAppDbContext ctx,
            IAppCurrentUser currentUser,
            int transportOrderId,
            CancellationToken ct)
    {
        // Resolve the active driver and restrict order access.
        var driverId = await DriverTransportAccessRules
            .GetActiveDriverIdAsync(ctx, currentUser, ct);

        var order = await DriverTransportAccessRules
            .GetAccessibleOrders(ctx, driverId)
            .SingleOrDefaultAsync(
                x => x.Id == transportOrderId, ct)
            ?? throw new MarketNotFoundException(
                "Transportni nalog nije pronađen.");

        // Documentation can only be submitted after completion.
        if (order.Status != TransportOrderStatus.Completed)
        {
            throw new MarketConflictException(
                "CMR dokumentaciju moguće je dostaviti " +
                "samo za izvršeni transport.");
        }

        return order;
    }

    /// <summary>
    /// Validates whether a new CMR version can be submitted.
    /// The first submission is allowed, but subsequent versions
    /// require the previous version to be rejected.
    /// </summary>
    public static void EnsureCanSubmitVersion(
        CmrReviewStatus? latestReviewStatus)
    {
        // Allow the first document submission.
        if (latestReviewStatus is null)
        {
            return;
        }

        // An accepted document must remain unchanged.
        if (latestReviewStatus == CmrReviewStatus.Accepted)
        {
            throw new MarketConflictException(
                "Prihvaćeni CMR dokument nije moguće zamijeniti.");
        }

        // Prevent another submission while a review is pending.
        if (latestReviewStatus != CmrReviewStatus.Rejected)
        {
            throw new MarketConflictException(
                "Nova verzija CMR dokumenta može se dostaviti " +
                "samo nakon odbijanja prethodne verzije.");
        }
    }
}
