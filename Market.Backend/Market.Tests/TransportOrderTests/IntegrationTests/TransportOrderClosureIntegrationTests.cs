using System.Net;
using System.Net.Http.Json;
using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.CmrDocuments.Queries.GetDocuments;
using Market.Application.Modules.TransportOrders.Commands.Close;
using Market.Application.Modules.TransportOrders.Queries.GetById;
using Market.Domain.Entities.Documents;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Transport;
using Market.Domain.Enums;
using Market.Infrastructure.Common;
using Market.Tests.CmrDocumentTests.IntegrationTests;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Market.Tests.TransportOrderTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class TransportOrderClosureIntegrationTests
{
    private sealed class ClosureFactory : CustomWebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            var name = Guid.NewGuid().ToString();
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IDbContextOptionsConfiguration<DatabaseContext>>();
                services.AddDbContext<DatabaseContext>(options => options.UseInMemoryDatabase(name));
            });
        }
    }

    private static TransportOrderEntity CreateOrder(MarketUserEntity user) => new()
    {
        Client = new ClientEntity { Name = "Test" },
        CreatedByUser = user,
        Status = TransportOrderStatus.Completed,
        CargoDescription = "Teret",
        LoadingAddress = "Tuzla",
        UnloadingAddress = "Sarajevo",
        PlannedStartAtUtc = DateTime.UtcNow.AddHours(-3),
        PlannedEndAtUtc = DateTime.UtcNow.AddHours(-1),
        ActualStartAtUtc = DateTime.UtcNow.AddHours(-3),
        ActualEndAtUtc = DateTime.UtcNow.AddHours(-1),
        EndingMileageKm = 500
    };

    private static CmrDocumentEntity Document(TransportOrderEntity order, int version,
        CmrReviewStatus status = CmrReviewStatus.Accepted) => new()
    {
        TransportOrder = order,
        VersionNumber = version,
        ReviewStatus = status,
        UploadedByUser = order.CreatedByUser,
        UploadedAtUtc = DateTime.UtcNow,
        ReviewedByUser = status == CmrReviewStatus.PendingReview ? null : order.CreatedByUser,
        ReviewedAtUtc = status == CmrReviewStatus.PendingReview ? null : DateTime.UtcNow,
        RejectionReason = status == CmrReviewStatus.Rejected ? "Nedostaje potpis." : null,
        StorageKey = $"{Guid.NewGuid():N}.png",
        OriginalFileName = "test.png",
        ContentType = "image/png",
        FileSizeBytes = 100
    };

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Close_RequiresLatestAcceptance_AndLocksOrder(bool owner)
    {
        await using var factory = new ClosureFactory();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var email = owner ? ClosureFactory.OwnerEmail : ClosureFactory.DispatcherEmail;
        var user = await db.Users.SingleAsync(x => x.Email == email);
        var driverUser = await db.Users.SingleAsync(x => x.Email == ClosureFactory.DriverEmail);
        using var manager = await factory.GetAuthenticatedClientAsync(email,
            owner ? ClosureFactory.OwnerPassword : ClosureFactory.DispatcherPassword);
        using var driver = await factory.GetAuthenticatedClientAsync(ClosureFactory.DriverEmail, ClosureFactory.DriverPassword);
        using var anonymous = factory.CreateClient();

        var order = CreateOrder(user);
        order.Driver = new DriverEntity { UserId = driverUser.Id, IsEnabled = true };
        var deleted = CreateOrder(user);
        db.TransportOrders.AddRange(order, deleted);
        await db.SaveChangesAsync();
        db.TransportOrders.Remove(deleted);
        await db.SaveChangesAsync();
        var url = $"/api/transport-orders/{order.Id}";
        var close = url + "/close";
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.PostAsync(close, null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await driver.PostAsync(close, null)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await manager.PostAsync("/api/transport-orders/0/close", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await manager.PostAsync($"/api/transport-orders/{deleted.Id}/close", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await manager.PostAsync("/api/transport-orders/999999/close", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await manager.PostAsync(close, null)).StatusCode);

        db.CmrDocuments.Add(Document(order, 1));
        var newer = Document(order, 2, CmrReviewStatus.PendingReview);
        db.CmrDocuments.Add(newer);
        await db.SaveChangesAsync();
        Assert.Equal(HttpStatusCode.Conflict, (await manager.PostAsync(close, null)).StatusCode);
        newer.ReviewStatus = CmrReviewStatus.Rejected;
        newer.RejectionReason = "Nedostaje potpis.";
        newer.ReviewedByUser = user;
        newer.ReviewedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        Assert.Equal(HttpStatusCode.Conflict, (await manager.PostAsync(close, null)).StatusCode);
        Assert.False((await manager.GetFromJsonAsync<GetTransportOrderByIdQueryDto>(url))!.CanClose);
        Assert.False(await db.TransportStatusHistories.AnyAsync());

        db.CmrDocuments.Add(Document(order, 3));
        var removed = Document(order, 4, CmrReviewStatus.PendingReview);
        db.CmrDocuments.Add(removed);
        await db.SaveChangesAsync();
        db.CmrDocuments.Remove(removed);
        await db.SaveChangesAsync();
        Assert.True((await manager.GetFromJsonAsync<GetTransportOrderByIdQueryDto>(url))!.CanClose);
        var before = DateTime.UtcNow;
        Assert.Equal(HttpStatusCode.NoContent, (await manager.PostAsync(close, null)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await manager.PostAsync(close, null)).StatusCode);

        var details = await manager.GetFromJsonAsync<GetTransportOrderByIdQueryDto>(url);
        Assert.Equal(TransportOrderStatus.Closed, details!.Status);
        Assert.False(details.CanClose);
        Assert.Equal(user.Id, details.ClosedByUserId);
        Assert.InRange(details.ClosedAtUtc!.Value, before, DateTime.UtcNow);
        Assert.Equal(DateTimeKind.Utc, details.ClosedAtUtc.Value.Kind);
        var audit = await db.TransportStatusHistories.SingleAsync();
        Assert.Equal(TransportOrderStatus.Completed, audit.PreviousStatus);
        Assert.Equal(TransportOrderStatus.Closed, audit.NewStatus);
        Assert.Equal(details.ClosedAtUtc, audit.ChangedAtUtc);
        Assert.Equal(user.Id, audit.ChangedByUserId);

        Assert.Equal(HttpStatusCode.Conflict, (await manager.PutAsJsonAsync(url, details)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await manager.PostAsync(url + "/plan", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await manager.PostAsJsonAsync(url + "/assign",
            new { driverId = 1, vehicleId = 1 })).StatusCode);
        var execution = $"/api/driver-transports/{order.Id}";
        Assert.Equal(HttpStatusCode.OK, (await driver.GetAsync(execution)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await driver.PostAsync(execution + "/start", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await driver.PostAsJsonAsync(execution + "/complete",
            new { endingMileageKm = 900 })).StatusCode);
        foreach (var client in new[] { manager, driver })
        {
            var docs = await client.GetFromJsonAsync<List<GetCmrDocumentsResponse>>(url + "/cmr-documents");
            Assert.Equal(new[] { 3, 2, 1 }, docs!.Select(x => x.VersionNumber));
            Assert.Equal(CmrReviewStatus.Accepted, docs[0].ReviewStatus);
            Assert.Equal(newer.RejectionReason, docs[1].RejectionReason);
        }
        await db.Entry(order).ReloadAsync();
        Assert.Equal(500, order.EndingMileageKm);
        Assert.Equal(TransportOrderStatus.Closed, order.Status);
        Assert.Equal(1, await db.TransportStatusHistories.CountAsync());
    }

    private sealed class Dispatcher(int id) : IAppCurrentUser
    {
        public int? UserId => id;
        public string? Email => null;
        public bool IsAuthenticated => true;
        public UserRole? Role => UserRole.Dispatcher;
        public bool IsOwner => false;
        public bool IsDispatcher => true;
        public bool IsDriver => false;
    }

    [CmrReviewTests.LocalSqlFact]
    public async Task ConcurrentClosure_CommitsExactlyOneTransition()
    {
        var name = $"TransCoreClosureTests_{Guid.NewGuid():N}";
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseSqlServer($"Server=localhost;Database={name};Integrated Security=True;TrustServerCertificate=True")
            .Options;
        await using var db = new DatabaseContext(options, TimeProvider.System);
        Assert.True(await db.Database.EnsureCreatedAsync());
        try
        {
            var user = new MarketUserEntity { Email = "dispatcher@example.test", Role = UserRole.Dispatcher };
            var order = CreateOrder(user);
            db.CmrDocuments.Add(Document(order, 1));
            await db.SaveChangesAsync();
            var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var command = new CloseTransportOrderCommand { Id = order.Id };

            async Task<bool> Close()
            {
                await using var context = new DatabaseContext(options, TimeProvider.System);
                var handler = new CloseTransportOrderCommandHandler(
                    context, new Dispatcher(user.Id), new TransactionService(context));
                await start.Task;
                try
                {
                    await handler.Handle(command, default);
                    return true;
                }
                catch (MarketConflictException)
                {
                    return false;
                }
            }

            var attempts = Task.WhenAll(Close(), Close());
            start.SetResult();
            var results = await attempts;
            Assert.NotEqual(results[0], results[1]);
            var audit = await db.TransportStatusHistories.SingleAsync();
            var details = await new GetTransportOrderByIdQueryHandler(db)
                .Handle(new GetTransportOrderByIdQuery { Id = order.Id }, default);
            Assert.Equal(TransportOrderStatus.Closed, details.Status);
            Assert.Equal(audit.ChangedAtUtc, details.ClosedAtUtc);
            Assert.Equal(user.Id, details.ClosedByUserId);
            Assert.Equal(CmrReviewStatus.Accepted, details.LatestCmrReviewStatus);
        }
        finally
        {
            await db.Database.EnsureDeletedAsync();
        }
    }
}
