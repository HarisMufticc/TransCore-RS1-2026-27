using Market.Domain.Common;
using Market.Domain.Entities.Identity;
using Market.Domain.Enums;

namespace Market.Domain.Entities.Settings;

/// <summary>
/// Stores personal display settings without granting permissions.
/// </summary>
public class UserSettingsEntity : BaseEntity
{
    public int UserId { get; set; }

    public ThemeType Theme { get; set; } = ThemeType.Light;

    public MarketUserEntity User { get; set; } = null!;
}
