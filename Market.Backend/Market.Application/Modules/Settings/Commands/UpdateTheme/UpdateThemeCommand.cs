using Market.Domain.Enums;

namespace Market.Application.Modules.Settings.Commands.UpdateTheme;

public sealed record UpdateThemeCommand(ThemeType? Theme) : IRequest;
