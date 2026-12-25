using Market.Application.Modules.Settings.Common;
using Market.Domain.Entities.Settings;

namespace Market.Application.Modules.Settings.Queries.Company;

public sealed class GetCompanySettingsQueryHandler(IAppDbContext ctx, IAppCurrentUser user)
    : IRequestHandler<GetCompanySettingsQuery, CompanySettingsDto>
{
    public async Task<CompanySettingsDto> Handle(GetCompanySettingsQuery request, CancellationToken ct)
    {
        SettingsAccess.RequireUser(user);
        return await ctx.CompanySettings.AsNoTracking()
            .Where(x => x.Id == CompanySettingsEntity.Constraints.SingletonId && !x.IsDeleted)
            .Select(x => new CompanySettingsDto(x.Name, x.Address, x.PhoneNumber, x.Email))
            .SingleOrDefaultAsync(ct) ?? new CompanySettingsDto("", "", "", "");
    }
}
