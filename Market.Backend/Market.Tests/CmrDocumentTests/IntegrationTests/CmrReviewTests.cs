using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.CmrDocuments.Commands.Accept;
using Market.Application.Modules.CmrDocuments.Commands.Reject;
using Market.Application.Modules.CmrDocuments.Queries.GetDocuments;
using Market.Application.Modules.CmrDocuments.Queries.Pending;
using Market.Domain.Entities.Documents;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Transport;
using Market.Domain.Enums;
using Market.Infrastructure.Common;
using Market.Tests.ConfigurationTests.UnitTests;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Market.Tests.CmrDocumentTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public sealed class CmrReviewTests
{
    private const string Pending = "/api/cmr-documents/pending";

    private sealed class ReviewFactory(string path) : CustomWebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            var name = Guid.NewGuid().ToString();
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IDbContextOptionsConfiguration<DatabaseContext>>();
                services.AddDbContext<DatabaseContext>(options => options.UseInMemoryDatabase(name));
                services.AddSingleton<ICmrFileStorage>(new CmrFileStorage(
                    new FakeHostEnvironment("IntegrationTests") { ContentRootPath = path }));
            });
        }
    }

    [Fact]
    public async Task DispatcherReviews_PreserveVersionsAndRestrictAccess()
    {
        var root = Directory.CreateTempSubdirectory("CmrReview-");
        try
        {
            await using var factory = new ReviewFactory(root.FullName);
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var driverId = await db.Users.Where(x => x.Email == ReviewFactory.DriverEmail)
                .Select(x => x.Id).SingleAsync();
            var reviewer = await db.Users.Where(x => x.Email == ReviewFactory.DispatcherEmail)
                .Select(x => x.Id).SingleAsync();
            var order = new TransportOrderEntity
            {
                Driver = new DriverEntity { UserId = driverId, IsEnabled = true },
                Status = TransportOrderStatus.Completed,
                CreatedByUserId = reviewer
            };
            db.TransportOrders.Add(order);
            await db.SaveChangesAsync();
            var url = $"/api/transport-orders/{order.Id}/cmr-documents";
            using var driver = await factory.GetAuthenticatedClientAsync(ReviewFactory.DriverEmail, ReviewFactory.DriverPassword);
            using var dispatcher = await factory.GetAuthenticatedClientAsync(ReviewFactory.DispatcherEmail, ReviewFactory.DispatcherPassword);
            using var owner = await factory.GetAuthenticatedClientAsync();
            using var anonymous = factory.CreateClient();

            Assert.Equal(HttpStatusCode.Created, await Upload(driver, url));
            var first = Assert.Single((await dispatcher.GetFromJsonAsync<List<PendingCmrDocumentDto>>(Pending))!);
            var path = $"{url}/{first.Id}";
            var reason = new { rejectionReason = "  Nedostaje potpis.  " };
            foreach (var client in new[] { anonymous, owner, driver })
            {
                var expected = client == anonymous ? HttpStatusCode.Unauthorized : HttpStatusCode.Forbidden;
                Assert.Equal(expected, (await client.PostAsync(path + "/accept", null)).StatusCode);
                Assert.Equal(expected, (await client.PostAsJsonAsync(path + "/reject", reason)).StatusCode);
                Assert.Equal(expected, (await client.GetAsync(Pending)).StatusCode);
            }

            Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync(url)).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await dispatcher.PostAsync(url + "/0/accept", null)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await dispatcher.PostAsync(
                $"/api/transport-orders/{order.Id + 1}/cmr-documents/{first.Id}/accept", null)).StatusCode);
            foreach (var value in new string?[] { null, "  ", new string('a', 1001) })
                Assert.Equal(HttpStatusCode.BadRequest, (await dispatcher.PostAsJsonAsync(
                    path + "/reject", new { rejectionReason = value })).StatusCode);

            order.Status = TransportOrderStatus.InProgress;
            await db.SaveChangesAsync();
            Assert.Equal(HttpStatusCode.Conflict, (await dispatcher.PostAsync(path + "/accept", null)).StatusCode);
            order.Status = TransportOrderStatus.Completed;
            await db.SaveChangesAsync();

            Assert.Equal(HttpStatusCode.NoContent, (await dispatcher.PostAsJsonAsync(path + "/reject", reason)).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await dispatcher.PostAsync(path + "/accept", null)).StatusCode);
            Assert.Equal(HttpStatusCode.Created, await Upload(driver, url));
            var second = Assert.Single((await dispatcher.GetFromJsonAsync<List<PendingCmrDocumentDto>>(Pending))!);
            Assert.Equal(2, second.VersionNumber);
            Assert.Equal(HttpStatusCode.Conflict, (await dispatcher.PostAsync(path + "/accept", null)).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await dispatcher.PostAsync($"{url}/{second.Id}/accept", null)).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await dispatcher.PostAsJsonAsync($"{url}/{second.Id}/reject", reason)).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, await Upload(driver, url));
            Assert.Empty((await dispatcher.GetFromJsonAsync<List<PendingCmrDocumentDto>>(Pending))!);

            var history = await driver.GetFromJsonAsync<List<GetCmrDocumentsResponse>>(url);
            Assert.Equal(2, history!.Count);
            Assert.Equal(CmrReviewStatus.Accepted, history[0].ReviewStatus);
            Assert.Null(history[0].RejectionReason);
            Assert.Equal(CmrReviewStatus.Rejected, history[1].ReviewStatus);
            Assert.Equal("Nedostaje potpis.", history[1].RejectionReason);
            Assert.All(history, item =>
            {
                Assert.Equal(reviewer, item.ReviewedByUserId);
                Assert.NotNull(item.ReviewedAtUtc);
            });
            Assert.Equal(2, root.GetFiles("*", SearchOption.AllDirectories).Length);
            await db.Entry(order).ReloadAsync();
            Assert.Equal(TransportOrderStatus.Completed, order.Status);
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    private static async Task<HttpStatusCode> Upload(HttpClient client, string url)
    {
        using var form = new MultipartFormDataContent();
        var image = new ByteArrayContent(Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAANSURBVBhXY/j///9/AAn7A/0FQ0XKAAAAAElFTkSuQmCC"));
        image.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(image, "file", "cmr.png");
        using var response = await client.PostAsync(url, form);
        return response.StatusCode;
    }

    private sealed class Dispatcher(int id) : IAppCurrentUser
    {
        public int? UserId => id;
        public string? Email => null;
        public bool IsAuthenticated => true;
        public UserRole? Role => UserRole.Dispatcher;
        public bool IsDispatcher => true;
        public bool IsOwner => false;
        public bool IsDriver => false;
    }

    public sealed class LocalSqlFactAttribute : FactAttribute
    {
        public LocalSqlFactAttribute()
        {
            if (Environment.GetEnvironmentVariable("TRANSCORE_TEST_SQL") != "1")
                Skip = "Set TRANSCORE_TEST_SQL=1 to create a disposable database on local SQL Server.";
        }
    }

    [LocalSqlFact]
    public async Task ConcurrentDecisions_OnlyOneCommits()
    {
        var database = $"TransCoreReviewTests_{Guid.NewGuid():N}";
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseSqlServer($"Server=localhost;Database={database};Integrated Security=True;TrustServerCertificate=True")
            .Options;
        await using var db = new DatabaseContext(options, TimeProvider.System);
        Assert.True(await db.Database.EnsureCreatedAsync());
        try
        {
            var user = new MarketUserEntity { Email = "review@example.test", Role = UserRole.Dispatcher };
            var order = new TransportOrderEntity
            {
                Client = new ClientEntity { Name = "Test" },
                CreatedByUser = user,
                Status = TransportOrderStatus.Completed,
                PlannedStartAtUtc = DateTime.UtcNow,
                PlannedEndAtUtc = DateTime.UtcNow.AddHours(1)
            };
            var document = new CmrDocumentEntity
            {
                TransportOrder = order, UploadedByUser = user, UploadedAtUtc = DateTime.UtcNow,
                VersionNumber = 1, FileSizeBytes = 100, StorageKey = "test.png",
                OriginalFileName = "test.png", ContentType = "image/png"
            };
            db.CmrDocuments.Add(document);
            await db.SaveChangesAsync();
            var reviewer = new Dispatcher(user.Id);
            var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            async Task<bool> Decide(bool accept)
            {
                await using var context = new DatabaseContext(options, TimeProvider.System);
                var transaction = new TransactionService(context);
                await start.Task;
                try
                {
                    if (accept)
                        await new AcceptCmrDocumentCommandHandler(context, reviewer, transaction)
                            .Handle(new() { TransportOrderId = order.Id, DocumentId = document.Id }, default);
                    else
                        await new RejectCmrDocumentCommandHandler(context, reviewer, transaction)
                            .Handle(new() { TransportOrderId = order.Id, DocumentId = document.Id,
                                RejectionReason = "Nedostaje potpis." }, default);
                    return true;
                }
                catch (MarketConflictException)
                {
                    return false;
                }
            }

            var decisions = Task.WhenAll(Decide(true), Decide(false));
            start.SetResult();
            var results = await decisions;
            Assert.NotEqual(results[0], results[1]);
            await db.Entry(document).ReloadAsync();
            Assert.Equal(results[0] ? CmrReviewStatus.Accepted : CmrReviewStatus.Rejected, document.ReviewStatus);
            Assert.Equal(results[0] ? null : "Nedostaje potpis.", document.RejectionReason);
            Assert.Equal(user.Id, document.ReviewedByUserId);
            Assert.NotNull(document.ReviewedAtUtc);
        }
        finally
        {
            await db.Database.EnsureDeletedAsync();
        }
    }
}
