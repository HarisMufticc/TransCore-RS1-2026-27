using Market.Domain.Common;

namespace Market.Domain.Entities.Settings;

/// <summary>
/// Represents the settings of the single transport company.
/// </summary>
public class CompanySettingsEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public static class Constraints
    {
        public const int NameMaxLength = 150;
        public const int AddressMaxLength = 200;
        public const int PhoneNumberMaxLength = 30;
        public const int EmailMaxLength = 200;
        public const int SingletonId = 1;
    }
}
