using Market.Domain.Entities.Settings;
using Market.Domain.Enums;

namespace Market.Infrastructure.Database.Configurations.Settings;

public sealed class UserSettingsConfiguration : IEntityTypeConfiguration<UserSettingsEntity>
{
    public void Configure(EntityTypeBuilder<UserSettingsEntity> builder)
    {
        builder.ToTable("UserSettings", table =>
        {
            table.HasCheckConstraint("CK_UserSettings_Theme",
                "[Theme] IN (0, 1)");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.Theme)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(ThemeType.Light);

        builder.HasOne(x => x.User)
            .WithOne(x => x.Settings)
            .HasForeignKey<UserSettingsEntity>(x => x.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.UserId)
            .IsUnique();
    }
}
