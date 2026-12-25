using Market.Application.Modules.Settings.Common;
using Market.Domain.Entities.Settings;

namespace Market.Application.Modules.Settings.Commands.UpdateTheme;

public sealed class UpdateThemeCommandHandler(IAppDbContext ctx, IAppCurrentUser user, ITransactionService transactions)
    : IRequestHandler<UpdateThemeCommand>
{
    public Task Handle(UpdateThemeCommand request, CancellationToken ct)
    {
        var id = SettingsAccess.RequireUser(user);
        return transactions.ExecuteSerializableAsync(async token =>
        {
            // The unique user key also covers soft-deleted rows.
            var settings = await ctx.UserSettings.IgnoreQueryFilters()
                .SingleOrDefaultAsync(x => x.UserId == id, token);
            if (settings is null)
            {
                settings = new UserSettingsEntity { UserId = id };
                ctx.UserSettings.Add(settings);
            }

            settings.IsDeleted = false;
            settings.Theme = request.Theme!.Value;
            await ctx.SaveChangesAsync(token);
        }, ct);
    }
}
