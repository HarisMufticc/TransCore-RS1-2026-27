using Market.Application.Modules.Settings.Common;
using Market.Domain.Entities.Settings;

namespace Market.Application.Modules.Settings.Commands.UpdateCompany;

public sealed class UpdateCompanySettingsCommandHandler(IAppDbContext ctx, IAppCurrentUser user, ITransactionService transactions)
    : IRequestHandler<UpdateCompanySettingsCommand>
{
    public Task Handle(UpdateCompanySettingsCommand request, CancellationToken ct)
    {
        SettingsAccess.RequireUser(user);
        if (!user.IsOwner)
            throw new MarketForbiddenException("Samo vlasnik može mijenjati podatke firme.");

        return transactions.ExecuteSerializableAsync(async token =>
        {
            const int id = CompanySettingsEntity.Constraints.SingletonId;
            var company = await ctx.CompanySettings.IgnoreQueryFilters()
                .SingleOrDefaultAsync(x => x.Id == id, token);
            if (company is null)
            {
                company = new CompanySettingsEntity { Id = id };
                ctx.CompanySettings.Add(company);
            }

            company.IsDeleted = false;
            company.Name = request.Name.Trim();
            company.Address = request.Address.Trim();
            company.PhoneNumber = request.PhoneNumber.Trim();
            company.Email = request.Email.Trim();
            await ctx.SaveChangesAsync(token);
        }, ct);
    }
}
