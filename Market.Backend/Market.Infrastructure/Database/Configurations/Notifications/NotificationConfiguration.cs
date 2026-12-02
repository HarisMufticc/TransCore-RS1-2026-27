using Market.Domain.Entities.Notifications;
using Market.Domain.Enums;

namespace Market.Infrastructure.Database.Configurations.Notifications;

public sealed class NotificationConfiguration : IEntityTypeConfiguration<NotificationEntity>
{
    public void Configure(EntityTypeBuilder<NotificationEntity> builder)
    {
        builder.ToTable("Notifications", table =>
        {
            table.HasCheckConstraint("CK_Notifications_Type",
                "[Type] IN (1, 2, 3)");
            table.HasCheckConstraint("CK_Notifications_EventReference",
                "([Type] IN (1, 2) AND [CmrDocumentId] IS NOT NULL AND [VehicleId] IS NULL AND [RegistrationExpiryDate] IS NULL) OR ([Type] = 3 AND [CmrDocumentId] IS NULL AND [VehicleId] IS NOT NULL AND [RegistrationExpiryDate] IS NOT NULL)");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RecipientUserId)
            .IsRequired();

        builder.Property(x => x.Type)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(NotificationEntity.Constraints.TitleMaxLength);

        builder.Property(x => x.Message)
            .IsRequired()
            .HasMaxLength(NotificationEntity.Constraints.MessageMaxLength);

        builder.Property(x => x.CmrDocumentId)
            .IsRequired(false);

        builder.Property(x => x.VehicleId)
            .IsRequired(false);

        builder.Property(x => x.RegistrationExpiryDate)
            .IsRequired(false)
            .HasColumnType("date");

        builder.Property(x => x.ReadAtUtc)
            .IsRequired(false);

        builder.Property(x => x.DeduplicationKey)
            .IsRequired()
            .HasMaxLength(NotificationEntity.Constraints.DeduplicationKeyMaxLength);

        builder.HasOne(x => x.RecipientUser)
            .WithMany(x => x.Notifications)
            .HasForeignKey(x => x.RecipientUserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CmrDocument)
            .WithMany(x => x.Notifications)
            .HasForeignKey(x => x.CmrDocumentId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Vehicle)
            .WithMany(x => x.Notifications)
            .HasForeignKey(x => x.VehicleId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.RecipientUserId, x.DeduplicationKey })
            .IsUnique();

        builder.HasIndex(x => new { x.RecipientUserId, x.ReadAtUtc, x.CreatedAtUtc });
    }
}
