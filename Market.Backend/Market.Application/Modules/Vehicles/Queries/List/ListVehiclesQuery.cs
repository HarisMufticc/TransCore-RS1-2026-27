namespace Market.Application.Modules.Vehicles.Queries.List;

public sealed class ListVehiclesQuery
    : BasePagedQuery<ListVehiclesQueryDto>
{
    public string? Search { get; init; }

    public bool? IsEnabled { get; init; }

    public bool? IsRegistrationExpired { get; init; }
}
