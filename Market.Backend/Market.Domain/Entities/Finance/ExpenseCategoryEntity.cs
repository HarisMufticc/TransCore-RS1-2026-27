using Market.Domain.Common;

namespace Market.Domain.Entities.Finance;

/// <summary>
/// Represents a category used to classify transport expenses.
/// </summary>
public class ExpenseCategoryEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsEnabled { get; set; } = true;

    public IReadOnlyCollection<TransportExpenseEntity> Expenses
    {
        get;
        private set;
    } = new List<TransportExpenseEntity>();

    public static class Constraints
    {
        public const int NameMaxLength = 100;
        public const int DescriptionMaxLength = 250;
    }
}
