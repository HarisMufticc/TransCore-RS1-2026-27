using Market.Domain.Entities.Transport;
using Market.Domain.Enums;
using Market.Application.Modules.TransportOrders.Common;

namespace Market.Application.Modules.TransportOrders.Commands.Assign;

public sealed class AssignTransportOrderCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ITransactionService transactionService)
    : IRequestHandler<AssignTransportOrderCommand>
{
    public async Task Handle(
        AssignTransportOrderCommand request,
        CancellationToken ct)
    {
        // Resolve the authenticated user.
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException(
                "Korisnik nije autentifikovan.");

        // Verify user permissions.
        if (!currentUser.IsOwner && !currentUser.IsDispatcher)
        {
            throw new MarketForbiddenException(
                "Nemate ovlaštenje za dodjelu transportnih resursa.");
        }

        // Execute the assignment within a serializable transaction.
        await transactionService.ExecuteSerializableAsync(
            token => AssignAsync(request, userId, token),
            ct);
    }

    private async Task AssignAsync(
        AssignTransportOrderCommand request,
        int userId,
        CancellationToken ct)
    {
        // Find the transport order.
        var order = await ctx.TransportOrders
            .FirstOrDefaultAsync(x =>
                x.Id == request.Id &&
                !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException(
                "Transportni nalog nije pronađen.");

        // Only planned orders can be assigned.
        if (order.Status != TransportOrderStatus.Planned)
        {
            throw new MarketConflictException(
                "Dodjela je moguća samo za nalog u statusu Planiran.");
        }

        // Prevent assignment of an already assigned order.
        if (order.DriverId.HasValue || order.VehicleId.HasValue)
        {
            throw new MarketConflictException(
                "Transportni nalog već ima dodijeljene resurse.");
        }

        // Find the selected driver.
        var driver = await ctx.Drivers
            .FirstOrDefaultAsync(x =>
                x.Id == request.DriverId &&
                !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException(
                "Odabrani vozač nije pronađen.");

        // Verify driver activity.
        if (!driver.IsEnabled)
        {
            throw new MarketConflictException(
                "Odabrani vozač nije aktivan.");
        }

        // Find the selected vehicle.
        var vehicle = await ctx.Vehicles
            .FirstOrDefaultAsync(x =>
                x.Id == request.VehicleId &&
                !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException(
                "Odabrano vozilo nije pronađeno.");

        // Verify vehicle activity.
        if (!vehicle.IsEnabled)
        {
            throw new MarketConflictException(
                "Odabrano vozilo nije aktivno.");
        }

        // Verify the planned transport interval.
        if (order.PlannedEndAtUtc <= order.PlannedStartAtUtc)
        {
            throw new MarketConflictException(
                "Planirani period transporta nije ispravan.");
        }

        // Convert the planned end to the business time zone.
        var businessTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById(
                "Europe/Sarajevo");

        var plannedEndUtc = DateTime.SpecifyKind(
            order.PlannedEndAtUtc,
            DateTimeKind.Utc);

        var plannedEndLocal =
            TimeZoneInfo.ConvertTimeFromUtc(
                plannedEndUtc,
                businessTimeZone);

        var plannedEndDate =
            DateOnly.FromDateTime(plannedEndLocal);

        // Verify vehicle registration validity.
        if (vehicle.RegistrationExpiryDate == default ||
            vehicle.RegistrationExpiryDate < plannedEndDate)
        {
            throw new MarketConflictException(
                "Registracija vozila ne važi tokom cijelog planiranog transporta.");
        }

        await TransportResourceAvailabilityRules.EnsureResourcesAvailableAsync(
            ctx,
            order.Id,
            driver.Id,
            vehicle.Id,
            order.PlannedStartAtUtc,
            order.PlannedEndAtUtc,
            ct);

        var previousStatus = order.Status;
        var assignedAtUtc = DateTime.UtcNow;

        // Assign the selected resources.
        order.DriverId = driver.Id;
        order.VehicleId = vehicle.Id;
        order.Status = TransportOrderStatus.Assigned;

        // Record the assignment history.
        var assignmentHistory =
            new TransportAssignmentHistoryEntity
            {
                TransportOrderId = order.Id,
                DriverId = driver.Id,
                VehicleId = vehicle.Id,
                AssignedByUserId = userId,
                AssignedAtUtc = assignedAtUtc
            };

        ctx.TransportAssignmentHistories.Add(
            assignmentHistory);

        // Record the status transition.
        var statusHistory =
            new TransportStatusHistoryEntity
            {
                TransportOrderId = order.Id,
                PreviousStatus = previousStatus,
                NewStatus = TransportOrderStatus.Assigned,
                ChangedByUserId = userId,
                ChangedAtUtc = assignedAtUtc
            };

        ctx.TransportStatusHistories.Add(statusHistory);

        // Persist all changes within the transaction.
        await ctx.SaveChangesAsync(ct);
    }
}