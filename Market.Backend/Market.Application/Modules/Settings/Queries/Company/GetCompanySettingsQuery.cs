namespace Market.Application.Modules.Settings.Queries.Company;

public sealed record GetCompanySettingsQuery : IRequest<CompanySettingsDto>;

public sealed record CompanySettingsDto(string Name, string Address, string PhoneNumber, string Email);
