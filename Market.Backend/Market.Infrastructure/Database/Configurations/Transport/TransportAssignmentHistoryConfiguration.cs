using Market.Domain.Entities.Transport;

namespace Market.Infrastructure.Database.Configurations.Transport;

public sealed class TransportAssignmentHistoryConfiguration : IEntityTypeConfiguration<TransportAssignmentHistoryEntity>
{
    public void Configure(EntityTypeBuilder<TransportAssignmentHistoryEntity> builder)
    {
        builder.ToTable("TransportAssignmentHistories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TransportOrderId)
            .IsRequired();

        builder.Property(x => x.DriverId)
            .IsRequired();

        builder.Property(x => x.VehicleId)
            .IsRequired();

        builder.Property(x => x.AssignedByUserId)
            .IsRequired();

        builder.Property(x => x.AssignedAtUtc)
            .IsRequired();

        builder.Property(x => x.Note)
            .IsRequired(false)
            .HasMaxLength(TransportAssignmentHistoryEntity.Constraints.NoteMaxLength);

        builder.HasOne(x => x.TransportOrder)
            .WithMany(x => x.AssignmentHistories)
            .HasForeignKey(x => x.TransportOrderId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Driver)
            .WithMany(x => x.AssignmentHistories)
            .HasForeignKey(x => x.DriverId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Vehicle)
            .WithMany(x => x.AssignmentHistories)
            .HasForeignKey(x => x.VehicleId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AssignedByUser)
            .WithMany()
            .HasForeignKey(x => x.AssignedByUserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TransportOrderId, x.AssignedAtUtc });
    }
}
