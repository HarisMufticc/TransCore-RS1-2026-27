using Market.Domain.Entities.Finance;

namespace Market.Infrastructure.Database.Configurations.Finance;

public sealed class ExpenseCategoryConfiguration : IEntityTypeConfiguration<ExpenseCategoryEntity>
{
    public void Configure(EntityTypeBuilder<ExpenseCategoryEntity> builder)
    {
        builder.ToTable("ExpenseCategories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(ExpenseCategoryEntity.Constraints.NameMaxLength);

        builder.Property(x => x.Description)
            .IsRequired(false)
            .HasMaxLength(ExpenseCategoryEntity.Constraints.DescriptionMaxLength);

        builder.Property(x => x.IsEnabled)
            .IsRequired();

        builder.HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
