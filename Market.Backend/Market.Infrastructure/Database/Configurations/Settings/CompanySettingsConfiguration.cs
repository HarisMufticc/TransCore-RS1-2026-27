using Market.Domain.Entities.Settings;

namespace Market.Infrastructure.Database.Configurations.Settings;

public sealed class CompanySettingsConfiguration : IEntityTypeConfiguration<CompanySettingsEntity>
{
    public void Configure(EntityTypeBuilder<CompanySettingsEntity> builder)
    {
        builder.ToTable("CompanySettings", table =>
        {
            table.HasCheckConstraint("CK_CompanySettings_Singleton",
                $"[Id] = {CompanySettingsEntity.Constraints.SingletonId}");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(CompanySettingsEntity.Constraints.NameMaxLength);

        builder.Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(CompanySettingsEntity.Constraints.AddressMaxLength);

        builder.Property(x => x.PhoneNumber)
            .IsRequired()
            .HasMaxLength(CompanySettingsEntity.Constraints.PhoneNumberMaxLength);

        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(CompanySettingsEntity.Constraints.EmailMaxLength);
    }
}
