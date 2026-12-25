using Market.Domain.Enums;

namespace Market.Application.Modules.Settings.Queries.Theme;

public sealed record GetThemeQuery : IRequest<ThemeDto>;

public sealed record ThemeDto(ThemeType Theme);
