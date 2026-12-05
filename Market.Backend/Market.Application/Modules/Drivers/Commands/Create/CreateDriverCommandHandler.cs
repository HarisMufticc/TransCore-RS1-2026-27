using Market.Domain.Entities.Transport;

namespace Market.Application.Modules.Drivers.Commands.Create;

public sealed class CreateDriverCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateDriverCommand, int>
{
    public async Task<int> Handle(
        CreateDriverCommand request,
        CancellationToken ct)
    {
        // Normalize input values.
        var firstName = request.FirstName.Trim();
        var lastName = request.LastName.Trim();
        var phoneNumber = request.PhoneNumber?.Trim();
        var drivingLicenseNumber = request.DrivingLicenseNumber?.Trim();

        // Prevent duplicate driving license numbers.
        if (!string.IsNullOrWhiteSpace(drivingLicenseNumber))
        {
            var normalizedLicenseNumber =
                drivingLicenseNumber.ToLowerInvariant();

            var licenseExists = await ctx.Drivers
                .AnyAsync(x =>
                    !x.IsDeleted &&
                    x.DrivingLicenseNumber != null &&
                    x.DrivingLicenseNumber.ToLower() ==
                        normalizedLicenseNumber,
                    ct);

            if (licenseExists)
            {
                throw new MarketConflictException(
                    "Vozač s unesenim brojem vozačke dozvole već postoji.");
            }
        }

        // Create a new active driver profile without a user account.
        var driver = new DriverEntity
        {
            FirstName = firstName,
            LastName = lastName,

            PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber)
                ? null
                : phoneNumber,

            DrivingLicenseNumber =
                string.IsNullOrWhiteSpace(drivingLicenseNumber)
                    ? null
                    : drivingLicenseNumber,

            IsEnabled = true,
            UserId = null
        };

        ctx.Drivers.Add(driver);

        await ctx.SaveChangesAsync(ct);

        return driver.Id;
    }
}