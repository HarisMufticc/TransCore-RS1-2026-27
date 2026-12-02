using Market.Domain.Entities.Finance;

namespace Market.Infrastructure.Database.Configurations.Finance;

public sealed class TransportExpenseConfiguration : IEntityTypeConfiguration<TransportExpenseEntity>
{
    public void Configure(EntityTypeBuilder<TransportExpenseEntity> builder)
    {
        builder.ToTable("TransportExpenses", table =>
        {
            table.HasCheckConstraint("CK_TransportExpenses_Amount",
                "[Amount] >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TransportOrderId)
            .IsRequired();

        builder.Property(x => x.ExpenseCategoryId)
            .IsRequired();

        builder.Property(x => x.Amount)
            .IsRequired()
            .HasPrecision(TransportExpenseEntity.Constraints.AmountPrecision, TransportExpenseEntity.Constraints.AmountScale);

        builder.Property(x => x.ExpenseDate)
            .IsRequired()
            .HasColumnType("date");

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(TransportExpenseEntity.Constraints.DescriptionMaxLength);

        builder.Property(x => x.RecordedByUserId)
            .IsRequired();

        builder.HasOne(x => x.TransportOrder)
            .WithMany(x => x.Expenses)
            .HasForeignKey(x => x.TransportOrderId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ExpenseCategory)
            .WithMany(x => x.Expenses)
            .HasForeignKey(x => x.ExpenseCategoryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.RecordedByUser)
            .WithMany()
            .HasForeignKey(x => x.RecordedByUserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TransportOrderId, x.ExpenseDate });

        builder.HasIndex(x => new { x.ExpenseCategoryId, x.ExpenseDate });
    }
}
