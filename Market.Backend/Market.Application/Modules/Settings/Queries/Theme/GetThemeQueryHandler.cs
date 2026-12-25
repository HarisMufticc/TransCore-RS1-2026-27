using Market.Application.Modules.Settings.Common;
using Market.Domain.Enums;

namespace Market.Application.Modules.Settings.Queries.Theme;

public sealed class GetThemeQueryHandler(IAppDbContext ctx, IAppCurrentUser user)
    : IRequestHandler<GetThemeQuery, ThemeDto>
{
    public async Task<ThemeDto> Handle(GetThemeQuery request, CancellationToken ct)
    {
        var id = SettingsAccess.RequireUser(user);
        return await ctx.UserSettings.AsNoTracking()
            .Where(x => x.UserId == id && !x.IsDeleted)
            .Select(x => new ThemeDto(x.Theme))
            .SingleOrDefaultAsync(ct) ?? new ThemeDto(ThemeType.Light);
    }
}
