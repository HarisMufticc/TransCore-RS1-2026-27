namespace Market.Infrastructure.Database.Configurations.Identity;

public sealed class RefreshTokenEntityConfiguration
    : IEntityTypeConfiguration<RefreshTokenEntity>
{
    public void Configure(
        EntityTypeBuilder<RefreshTokenEntity> b)
    {
        b.ToTable("RefreshTokens");

        b.HasKey(x => x.Id);

        // Prevent duplicate refresh tokens for the same user.
        b.HasIndex(x => new { x.UserId, x.TokenHash })
            .IsUnique();

        b.Property(x => x.TokenHash)
            .IsRequired();

        b.Property(x => x.ExpiresAtUtc)
            .IsRequired();

        // Newly created refresh tokens are not revoked.
        b.Property(x => x.IsRevoked)
            .HasDefaultValue(false)
            .IsConcurrencyToken();

        b.Property(x => x.Fingerprint)
            .HasMaxLength(200);

        // Store the session version for refresh token validation.
        b.Property(x => x.TokenVersion)
            .HasDefaultValue(0)
            .IsRequired();
    }
}