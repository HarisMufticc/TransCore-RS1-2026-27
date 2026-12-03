namespace Market.Application.Modules.Auth.Queries.GetMe;

/// <summary>
/// Retrieves the profile of the currently authenticated user.
/// </summary>
public sealed class GetMeQueryHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser)
    : IRequestHandler<GetMeQuery, GetMeQueryDto>
{
    public async Task<GetMeQueryDto> Handle(
        GetMeQuery request,
        CancellationToken ct)
    {
        // Retrieve the authenticated user's identifier from the JWT.
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException(
                "Korisnik nije prijavljen.");

        // Retrieve the profile of an active user with an assigned role.
        var dto = await ctx.Users
            .AsNoTracking()
            .Where(x =>
                x.Id == userId
                && x.IsEnabled
                && x.Role != null)
            .Select(x => new GetMeQueryDto
            {
                Id = x.Id,

                Email = x.Email,

                Firstname = x.Firstname,

                Lastname = x.Lastname,

                Address = x.Address,

                City = x.City,

                Role = x.Role!.Value
            })
            .FirstOrDefaultAsync(ct);

        // Reject the request if the user account is no longer available.
        return dto
            ?? throw new MarketUnauthorizedException(
                "Korisnički račun nije dostupan.");
    }
}