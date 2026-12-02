using Market.Domain.Common;

namespace Market.Domain.Entities.Transport;

/// <summary>
/// Represents a client of the transport company.
/// </summary>
public class ClientEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string? TaxNumber { get; set; }

    public string? ContactPerson { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? Country { get; set; }

    public IReadOnlyCollection<TransportOrderEntity> TransportOrders
    {
        get;
        private set;
    } = new List<TransportOrderEntity>();

    public static class Constraints
    {
        public const int NameMaxLength = 150;
        public const int TaxNumberMaxLength = 30;
        public const int ContactPersonMaxLength = 100;
        public const int EmailMaxLength = 200;
        public const int PhoneNumberMaxLength = 30;
        public const int AddressMaxLength = 200;
        public const int CityMaxLength = 100;
        public const int CountryMaxLength = 100;
    }
}
