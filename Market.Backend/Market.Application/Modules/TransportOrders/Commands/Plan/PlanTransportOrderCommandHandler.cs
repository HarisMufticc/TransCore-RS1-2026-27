using Market.Application.Modules.TransportOrders.Commands.Create;
﻿using Market.Domain.Entities.Transport;
using Market.Domain.Enums;
using Market.Application.Modules.TransportOrders.Common;

namespace Market.Application.Modules.TransportOrders.Commands.Plan;

public sealed class PlanTransportOrderCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ITransactionService transactionService)
    : IRequestHandler<PlanTransportOrderCommand>
{
    public async Task Handle(
        PlanTransportOrderCommand request,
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
                "Nemate ovlaštenje za planiranje transportnog naloga.");
        }

        // Execute planning within a serializable transaction.
        await transactionService.ExecuteSerializableAsync(
            token => PlanAsync(request, userId, token),
            ct);
    }

    private async Task PlanAsync(
        PlanTransportOrderCommand request,
        int userId,
        CancellationToken ct)
    {
        // Find the existing transport order.
        var order = await ctx.TransportOrders
            .FirstOrDefaultAsync(x =>
                x.Id == request.Id &&
                !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException(
                "Transportni nalog nije pronađen.");

        // Only draft orders can be planned.
        if (!TransportOrderStatusRules.CanTransition(order.Status, TransportOrderStatus.Planned))
        {
            throw new MarketConflictException(
                "Moguće je planirati samo nalog u statusu nacrta.");
        }

        // Verify that the selected client still exists.
        var clientExists = await ctx.Clients.AnyAsync(x =>
            x.Id == order.ClientId &&
            !x.IsDeleted, ct);

        if (!clientExists)
        {
            throw new MarketNotFoundException(
                "Klijent transportnog naloga nije pronađen.");
        }

        // Reuse the draft rules for persisted data, including older records.
        var validation = await new CreateTransportOrderCommandValidator().ValidateAsync(
            new CreateTransportOrderCommand
            {
                ClientId = order.ClientId,
                CargoDescription = order.CargoDescription,
                LoadingAddress = order.LoadingAddress,
                UnloadingAddress = order.UnloadingAddress,
                LoadingLatitude = order.LoadingLatitude,
                LoadingLongitude = order.LoadingLongitude,
                UnloadingLatitude = order.UnloadingLatitude,
                UnloadingLongitude = order.UnloadingLongitude,
                PlannedStartAtUtc = DateTime.SpecifyKind(order.PlannedStartAtUtc, DateTimeKind.Utc),
                PlannedEndAtUtc = DateTime.SpecifyKind(order.PlannedEndAtUtc, DateTimeKind.Utc),
                AgreedPrice = order.AgreedPrice,
                Notes = order.Notes
            }, ct);
        if (!validation.IsValid)
            throw new MarketConflictException(
                "Prije planiranja ispravite podatke nacrta: " + validation.Errors[0].ErrorMessage);

        // Verify the planned transport interval.
        if (order.PlannedEndAtUtc <= order.PlannedStartAtUtc)
        {
            throw new MarketConflictException(
                "Planirani završetak mora biti nakon početka transporta.");
        }

        // Draft orders must not have assigned resources.
        if (order.DriverId.HasValue || order.VehicleId.HasValue)
        {
            throw new MarketConflictException(
                "Nacrt ne smije sadržavati dodijeljene resurse.");
        }

        var previousStatus = order.Status;
        var changedAtUtc = DateTime.UtcNow;

        // Confirm transport planning.
        order.Status = TransportOrderStatus.Planned;

        // Record the status transition.
        var history = new TransportStatusHistoryEntity
        {
            TransportOrderId = order.Id,
            PreviousStatus = previousStatus,
            NewStatus = TransportOrderStatus.Planned,
            ChangedByUserId = userId,
            ChangedAtUtc = changedAtUtc
        };

        ctx.TransportStatusHistories.Add(history);

        // Persist changes within the transaction.
        await ctx.SaveChangesAsync(ct);
    }
}