using Market.Domain.Common;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Transport;

namespace Market.Domain.Entities.Finance;

/// <summary>
/// Represents a transport expense recorded in BAM.
/// </summary>
public class TransportExpenseEntity : BaseEntity
{
    public int TransportOrderId { get; set; }

    public int ExpenseCategoryId { get; set; }

    public decimal Amount { get; set; }

    public DateOnly ExpenseDate { get; set; }

    public string Description { get; set; } = string.Empty;

    public int RecordedByUserId { get; set; }

    public TransportOrderEntity TransportOrder { get; set; } = null!;

    public ExpenseCategoryEntity ExpenseCategory { get; set; } = null!;

    public MarketUserEntity RecordedByUser { get; set; } = null!;

    public static class Constraints
    {
        public const int DescriptionMaxLength = 500;
        public const int AmountPrecision = 18;
        public const int AmountScale = 2;
    }
}
