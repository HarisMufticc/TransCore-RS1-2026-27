using Market.Domain.Entities.Transport;

namespace Market.Infrastructure.Database.Configurations.Transport;

public sealed class DriverConfiguration : IEntityTypeConfiguration<DriverEntity>
{
    public void Configure(EntityTypeBuilder<DriverEntity> builder)
    {
        builder.ToTable("Drivers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(DriverEntity.Constraints.FirstNameMaxLength);

        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(DriverEntity.Constraints.LastNameMaxLength);

        builder.Property(x => x.PhoneNumber)
            .IsRequired(false)
            .HasMaxLength(DriverEntity.Constraints.PhoneNumberMaxLength);

        builder.Property(x => x.DrivingLicenseNumber)
            .IsRequired(false)
            .HasMaxLength(DriverEntity.Constraints.DrivingLicenseNumberMaxLength);

        builder.Property(x => x.IsEnabled)
            .IsRequired();

        // Reject concurrent claims of the same driver profile.
        builder.Property(x => x.UserId)
            .IsRequired(false)
            .IsConcurrencyToken();

        builder.HasOne(x => x.User)
            .WithOne(x => x.DriverProfile)
            .HasForeignKey<DriverEntity>(x => x.UserId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.UserId)
            .IsUnique()
            .HasFilter("[UserId] IS NOT NULL");
    }
}
