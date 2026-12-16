using Market.Domain.Enums;

namespace Market.Application.Modules.TransportOrders.Common;

public static class TransportOrderClosureRules
{
    public static string? GetBlockReason(TransportOrderStatus status, CmrReviewStatus? latestCmr)
    {
        if (status == TransportOrderStatus.Closed)
            return "Transportni nalog je već zatvoren.";

        if (!TransportOrderStatusRules.CanTransition(status, TransportOrderStatus.Closed))
            return "Zatvoriti se može samo izvršen transportni nalog.";

        return latestCmr switch
        {
            CmrReviewStatus.Accepted => null,
            null => "CMR dokument nije dostavljen.",
            CmrReviewStatus.PendingReview => "Posljednja verzija CMR dokumenta čeka pregled.",
            CmrReviewStatus.Rejected => "Posljednja verzija CMR dokumenta je odbijena.",
            _ => "Za zatvaranje naloga potreban je prihvaćen CMR dokument."
        };
    }
}
