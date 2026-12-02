using Market.Domain.Entities.Transport;
using Market.Domain.Enums;

namespace Market.Infrastructure.Database.Configurations.Transport;

public sealed class TransportStatusHistoryConfiguration : IEntityTypeConfiguration<TransportStatusHistoryEntity>
{
    public void Configure(EntityTypeBuilder<TransportStatusHistoryEntity> builder)
    {
        builder.ToTable("TransportStatusHistories", table =>
        {
            table.HasCheckConstraint("CK_TransportStatusHistories_PreviousStatus",
                "[PreviousStatus] IS NULL OR [PreviousStatus] IN (0, 1, 2, 3, 4, 5, 6)");
            table.HasCheckConstraint("CK_TransportStatusHistories_NewStatus",
                "[NewStatus] IN (0, 1, 2, 3, 4, 5, 6)");
            table.HasCheckConstraint("CK_TransportStatusHistories_StatusChange",
                "[PreviousStatus] IS NULL OR [PreviousStatus] <> [NewStatus]");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TransportOrderId)
            .IsRequired();

        builder.Property(x => x.PreviousStatus)
            .IsRequired(false)
            .HasConversion<int>();

        builder.Property(x => x.NewStatus)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.ChangedByUserId)
            .IsRequired();

        builder.Property(x => x.ChangedAtUtc)
            .IsRequired();

        builder.Property(x => x.Note)
            .IsRequired(false)
            .HasMaxLength(TransportStatusHistoryEntity.Constraints.NoteMaxLength);

        builder.HasOne(x => x.TransportOrder)
            .WithMany(x => x.StatusHistories)
            .HasForeignKey(x => x.TransportOrderId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ChangedByUser)
            .WithMany()
            .HasForeignKey(x => x.ChangedByUserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TransportOrderId, x.ChangedAtUtc });
    }
}
