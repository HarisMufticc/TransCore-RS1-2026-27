namespace Market.Application.Modules.Drivers.Queries.GetById;

public sealed class GetDriverByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetDriverByIdQuery, GetDriverByIdQueryDto>
{
    public async Task<GetDriverByIdQueryDto> Handle(
        GetDriverByIdQuery request,
        CancellationToken ct)
    {
        // Retrieve the requested non-deleted driver.
        var driver = await ctx.Drivers
            .AsNoTracking()
            .Where(x =>
                x.Id == request.Id &&
                !x.IsDeleted)
            .Select(x => new GetDriverByIdQueryDto
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                PhoneNumber = x.PhoneNumber,
                DrivingLicenseNumber = x.DrivingLicenseNumber,
                IsEnabled = x.IsEnabled,
                HasUserAccount = x.UserId.HasValue
            })
            .FirstOrDefaultAsync(ct);

        // Reject the request if the driver does not exist.
        if (driver is null)
        {
            throw new MarketNotFoundException(
                "Vozač nije pronađen.");
        }

        return driver;
    }
}