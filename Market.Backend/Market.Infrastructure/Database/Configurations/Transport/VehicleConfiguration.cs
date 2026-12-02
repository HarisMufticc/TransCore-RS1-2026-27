using Market.Domain.Entities.Transport;

namespace Market.Infrastructure.Database.Configurations.Transport;

public sealed class VehicleConfiguration : IEntityTypeConfiguration<VehicleEntity>
{
    public void Configure(EntityTypeBuilder<VehicleEntity> builder)
    {
        builder.ToTable("Vehicles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RegistrationPlate)
            .IsRequired()
            .HasMaxLength(VehicleEntity.Constraints.RegistrationPlateMaxLength);

        builder.Property(x => x.Brand)
            .IsRequired()
            .HasMaxLength(VehicleEntity.Constraints.BrandMaxLength);

        builder.Property(x => x.Model)
            .IsRequired()
            .HasMaxLength(VehicleEntity.Constraints.ModelMaxLength);

        builder.Property(x => x.RegistrationExpiryDate)
            .IsRequired()
            .HasColumnType("date");

        builder.Property(x => x.IsEnabled)
            .IsRequired();

        builder.HasIndex(x => x.RegistrationPlate)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(x => x.RegistrationExpiryDate);
    }
}
