namespace Market.Application.Modules.Settings.Common;

internal static class SettingsAccess
{
    public static int RequireUser(IAppCurrentUser user)
    {
        if (!user.IsAuthenticated || user.UserId is not int id)
            throw new MarketUnauthorizedException("Korisnik nije autentifikovan.");
        if (!user.IsOwner && !user.IsDispatcher && !user.IsDriver)
            throw new MarketForbiddenException("Nemate ovlaštenje za pristup postavkama.");

        return id;
    }
}
