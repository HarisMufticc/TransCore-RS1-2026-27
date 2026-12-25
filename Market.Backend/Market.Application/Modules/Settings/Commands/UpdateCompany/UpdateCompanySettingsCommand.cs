namespace Market.Application.Modules.Settings.Commands.UpdateCompany;

public sealed class UpdateCompanySettingsCommand : IRequest
{
    public string Name { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string PhoneNumber { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
}
