using Market.Domain.Entities.Transport;
using Market.Domain.Enums;

namespace Market.Infrastructure.Database.Configurations.Transport;

public sealed class TransportOrderConfiguration : IEntityTypeConfiguration<TransportOrderEntity>
{
    public void Configure(EntityTypeBuilder<TransportOrderEntity> builder)
    {
        builder.ToTable("TransportOrders", table =>
        {
            table.HasCheckConstraint("CK_TransportOrders_PlannedInterval",
                "[PlannedEndAtUtc] > [PlannedStartAtUtc]");
            table.HasCheckConstraint("CK_TransportOrders_AgreedPrice",
                "[AgreedPrice] >= 0");
            table.HasCheckConstraint("CK_TransportOrders_EndingMileage",
                "[EndingMileageKm] IS NULL OR [EndingMileageKm] >= 0");
            table.HasCheckConstraint("CK_TransportOrders_RouteDistance",
                "[RouteDistanceKm] IS NULL OR [RouteDistanceKm] >= 0");
            table.HasCheckConstraint("CK_TransportOrders_LoadingLatitude",
                "[LoadingLatitude] IS NULL OR [LoadingLatitude] BETWEEN -90 AND 90");
            table.HasCheckConstraint("CK_TransportOrders_LoadingLongitude",
                "[LoadingLongitude] IS NULL OR [LoadingLongitude] BETWEEN -180 AND 180");
            table.HasCheckConstraint("CK_TransportOrders_LoadingCoordinates",
                "([LoadingLatitude] IS NULL AND [LoadingLongitude] IS NULL) OR ([LoadingLatitude] IS NOT NULL AND [LoadingLongitude] IS NOT NULL)");
            table.HasCheckConstraint("CK_TransportOrders_UnloadingLatitude",
                "[UnloadingLatitude] IS NULL OR [UnloadingLatitude] BETWEEN -90 AND 90");
            table.HasCheckConstraint("CK_TransportOrders_UnloadingLongitude",
                "[UnloadingLongitude] IS NULL OR [UnloadingLongitude] BETWEEN -180 AND 180");
            table.HasCheckConstraint("CK_TransportOrders_UnloadingCoordinates",
                "([UnloadingLatitude] IS NULL AND [UnloadingLongitude] IS NULL) OR ([UnloadingLatitude] IS NOT NULL AND [UnloadingLongitude] IS NOT NULL)");
            table.HasCheckConstraint("CK_TransportOrders_RouteCoordinates",
                "[RouteDistanceKm] IS NULL OR ([LoadingLatitude] IS NOT NULL AND [LoadingLongitude] IS NOT NULL AND [UnloadingLatitude] IS NOT NULL AND [UnloadingLongitude] IS NOT NULL)");
            table.HasCheckConstraint("CK_TransportOrders_ActualInterval",
                "[ActualEndAtUtc] IS NULL OR ([ActualStartAtUtc] IS NOT NULL AND [ActualEndAtUtc] >= [ActualStartAtUtc])");
            table.HasCheckConstraint("CK_TransportOrders_Status",
                "[Status] IN (0, 1, 2, 3, 4, 5, 6)");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ClientId)
            .IsRequired();

        builder.Property(x => x.DriverId)
            .IsRequired(false);

        builder.Property(x => x.VehicleId)
            .IsRequired(false);

        builder.Property(x => x.CargoDescription)
            .IsRequired()
            .HasMaxLength(TransportOrderEntity.Constraints.CargoDescriptionMaxLength);

        builder.Property(x => x.LoadingAddress)
            .IsRequired()
            .HasMaxLength(TransportOrderEntity.Constraints.LoadingAddressMaxLength);

        builder.Property(x => x.UnloadingAddress)
            .IsRequired()
            .HasMaxLength(TransportOrderEntity.Constraints.UnloadingAddressMaxLength);

        builder.Property(x => x.LoadingLatitude)
            .IsRequired(false)
            .HasPrecision(TransportOrderEntity.Constraints.CoordinatePrecision, TransportOrderEntity.Constraints.CoordinateScale);

        builder.Property(x => x.LoadingLongitude)
            .IsRequired(false)
            .HasPrecision(TransportOrderEntity.Constraints.CoordinatePrecision, TransportOrderEntity.Constraints.CoordinateScale);

        builder.Property(x => x.UnloadingLatitude)
            .IsRequired(false)
            .HasPrecision(TransportOrderEntity.Constraints.CoordinatePrecision, TransportOrderEntity.Constraints.CoordinateScale);

        builder.Property(x => x.UnloadingLongitude)
            .IsRequired(false)
            .HasPrecision(TransportOrderEntity.Constraints.CoordinatePrecision, TransportOrderEntity.Constraints.CoordinateScale);

        builder.Property(x => x.RouteDistanceKm)
            .IsRequired(false)
            .HasPrecision(TransportOrderEntity.Constraints.DistancePrecision, TransportOrderEntity.Constraints.DistanceScale);

        builder.Property(x => x.PlannedStartAtUtc)
            .IsRequired();

        builder.Property(x => x.PlannedEndAtUtc)
            .IsRequired();

        builder.Property(x => x.ActualStartAtUtc)
            .IsRequired(false);

        builder.Property(x => x.ActualEndAtUtc)
            .IsRequired(false);

        builder.Property(x => x.EndingMileageKm)
            .IsRequired(false);

        builder.Property(x => x.AgreedPrice)
            .IsRequired()
            .HasPrecision(TransportOrderEntity.Constraints.MoneyPrecision, TransportOrderEntity.Constraints.MoneyScale);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(TransportOrderStatus.Draft);

        builder.Property(x => x.Notes)
            .IsRequired(false)
            .HasMaxLength(TransportOrderEntity.Constraints.NotesMaxLength);

        builder.Property(x => x.CreatedByUserId)
            .IsRequired();

        builder.HasOne(x => x.Client)
            .WithMany(x => x.TransportOrders)
            .HasForeignKey(x => x.ClientId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Driver)
            .WithMany(x => x.TransportOrders)
            .HasForeignKey(x => x.DriverId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Vehicle)
            .WithMany(x => x.TransportOrders)
            .HasForeignKey(x => x.VehicleId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CreatedByUser)
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.Status, x.PlannedStartAtUtc });

        builder.HasIndex(x => new { x.ClientId, x.PlannedStartAtUtc });

        builder.HasIndex(x => new { x.DriverId, x.PlannedStartAtUtc, x.PlannedEndAtUtc });

        builder.HasIndex(x => new { x.VehicleId, x.PlannedStartAtUtc, x.PlannedEndAtUtc });
    }
}
