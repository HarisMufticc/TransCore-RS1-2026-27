using Market.Domain.Enums;

namespace Market.Application.Modules.Drivers.Commands.Update;

public sealed class UpdateDriverCommandHandler(
    IAppDbContext ctx,
    ITransactionService transactionService)
    : IRequestHandler<UpdateDriverCommand>
{
    public async Task Handle(
        UpdateDriverCommand request,
        CancellationToken ct)
    {
        await transactionService.ExecuteSerializableAsync(
            token => UpdateAsync(request, token),
            ct);
    }

    private async Task UpdateAsync(
        UpdateDriverCommand request,
        CancellationToken ct)
    {
        var driver = await ctx.Drivers
            .FirstOrDefaultAsync(x =>
                x.Id == request.Id &&
                !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException(
                "Vozač nije pronađen.");

        var firstName = request.FirstName.Trim();
        var lastName = request.LastName.Trim();

        var phoneNumber =
            string.IsNullOrWhiteSpace(request.PhoneNumber)
                ? null
                : request.PhoneNumber.Trim();

        var drivingLicenseNumber =
            string.IsNullOrWhiteSpace(request.DrivingLicenseNumber)
                ? null
                : request.DrivingLicenseNumber.Trim();

        if (drivingLicenseNumber != null)
        {
            var licenseExists = await ctx.Drivers.AnyAsync(x =>
                !x.IsDeleted &&
                x.Id != request.Id &&
                x.DrivingLicenseNumber != null &&
                x.DrivingLicenseNumber.ToLower() ==
                    drivingLicenseNumber.ToLower(), ct);

            if (licenseExists)
            {
                throw new MarketConflictException(
                    "Vozač s ovim brojem vozačke dozvole već postoji.");
            }
        }

        if (driver.IsEnabled && !request.IsEnabled)
        {
            // Completed orders still block deactivation
            // until they are closed.
            var hasUnfinishedOrders =
                await ctx.TransportOrders.AnyAsync(x =>
                    !x.IsDeleted &&
                    x.DriverId == driver.Id &&
                    (
                        x.Status == TransportOrderStatus.Assigned ||
                        x.Status == TransportOrderStatus.InProgress ||
                        x.Status == TransportOrderStatus.Completed
                    ), ct);

            if (hasUnfinishedOrders)
            {
                throw new MarketConflictException(
                    "Vozača s nezavršenim transportnim nalozima " +
                    "nije moguće deaktivirati.");
            }
        }

        driver.FirstName = firstName;
        driver.LastName = lastName;
        driver.PhoneNumber = phoneNumber;
        driver.DrivingLicenseNumber = drivingLicenseNumber;
        driver.IsEnabled = request.IsEnabled;

        // User account links are managed exclusively
        // by the Users module.

        await ctx.SaveChangesAsync(ct);
    }
}