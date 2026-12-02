using Market.Domain.Entities.Transport;

namespace Market.Infrastructure.Database.Configurations.Transport;

public sealed class ClientConfiguration : IEntityTypeConfiguration<ClientEntity>
{
    public void Configure(EntityTypeBuilder<ClientEntity> builder)
    {
        builder.ToTable("Clients");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(ClientEntity.Constraints.NameMaxLength);

        builder.Property(x => x.TaxNumber)
            .IsRequired(false)
            .HasMaxLength(ClientEntity.Constraints.TaxNumberMaxLength);

        builder.Property(x => x.ContactPerson)
            .IsRequired(false)
            .HasMaxLength(ClientEntity.Constraints.ContactPersonMaxLength);

        builder.Property(x => x.Email)
            .IsRequired(false)
            .HasMaxLength(ClientEntity.Constraints.EmailMaxLength);

        builder.Property(x => x.PhoneNumber)
            .IsRequired(false)
            .HasMaxLength(ClientEntity.Constraints.PhoneNumberMaxLength);

        builder.Property(x => x.Address)
            .IsRequired(false)
            .HasMaxLength(ClientEntity.Constraints.AddressMaxLength);

        builder.Property(x => x.City)
            .IsRequired(false)
            .HasMaxLength(ClientEntity.Constraints.CityMaxLength);

        builder.Property(x => x.Country)
            .IsRequired(false)
            .HasMaxLength(ClientEntity.Constraints.CountryMaxLength);
    }
}
