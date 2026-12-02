using Market.Domain.Entities.Documents;
using Market.Domain.Enums;

namespace Market.Infrastructure.Database.Configurations.Documents;

public sealed class CmrDocumentConfiguration : IEntityTypeConfiguration<CmrDocumentEntity>
{
    public void Configure(EntityTypeBuilder<CmrDocumentEntity> builder)
    {
        builder.ToTable("CmrDocuments", table =>
        {
            table.HasCheckConstraint("CK_CmrDocuments_VersionNumber",
                $"[VersionNumber] >= {CmrDocumentEntity.Constraints.MinimumVersionNumber}");
            table.HasCheckConstraint("CK_CmrDocuments_FileSize",
                $"[FileSizeBytes] > 0 AND [FileSizeBytes] <= {CmrDocumentEntity.Constraints.MaxFileSizeBytes}");
            table.HasCheckConstraint("CK_CmrDocuments_ReviewStatus",
                "[ReviewStatus] IN (0, 1, 2)");
            table.HasCheckConstraint("CK_CmrDocuments_ReviewDetails",
                "([ReviewStatus] = 0 AND [ReviewedByUserId] IS NULL AND [ReviewedAtUtc] IS NULL AND [RejectionReason] IS NULL) OR ([ReviewStatus] = 1 AND [ReviewedByUserId] IS NOT NULL AND [ReviewedAtUtc] IS NOT NULL AND [RejectionReason] IS NULL) OR ([ReviewStatus] = 2 AND [ReviewedByUserId] IS NOT NULL AND [ReviewedAtUtc] IS NOT NULL AND [RejectionReason] IS NOT NULL)");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TransportOrderId)
            .IsRequired();

        builder.Property(x => x.VersionNumber)
            .IsRequired();

        builder.Property(x => x.OriginalFileName)
            .IsRequired()
            .HasMaxLength(CmrDocumentEntity.Constraints.OriginalFileNameMaxLength);

        builder.Property(x => x.StorageKey)
            .IsRequired()
            .HasMaxLength(CmrDocumentEntity.Constraints.StorageKeyMaxLength);

        builder.Property(x => x.ContentType)
            .IsRequired()
            .HasMaxLength(CmrDocumentEntity.Constraints.ContentTypeMaxLength);

        builder.Property(x => x.FileSizeBytes)
            .IsRequired();

        builder.Property(x => x.UploadedByUserId)
            .IsRequired();

        builder.Property(x => x.UploadedAtUtc)
            .IsRequired();

        builder.Property(x => x.ReviewStatus)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(CmrReviewStatus.PendingReview);

        builder.Property(x => x.ReviewedByUserId)
            .IsRequired(false);

        builder.Property(x => x.ReviewedAtUtc)
            .IsRequired(false);

        builder.Property(x => x.RejectionReason)
            .IsRequired(false)
            .HasMaxLength(CmrDocumentEntity.Constraints.RejectionReasonMaxLength);

        builder.HasOne(x => x.TransportOrder)
            .WithMany(x => x.CmrDocuments)
            .HasForeignKey(x => x.TransportOrderId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.UploadedByUser)
            .WithMany()
            .HasForeignKey(x => x.UploadedByUserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ReviewedByUser)
            .WithMany()
            .HasForeignKey(x => x.ReviewedByUserId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TransportOrderId, x.VersionNumber })
            .IsUnique();

        builder.HasIndex(x => x.ReviewStatus);
    }
}
