using FluentValidation;
using Market.Application.Abstractions;
using Market.Application.Common;
using Market.Domain.Entities.Documents;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Settings;
using Market.Domain.Entities.Transport;
using Market.Domain.Enums;
using Market.Infrastructure.Documents;
using Microsoft.Extensions.Configuration;
using QuestPDF.Fluent;
using System.Data;
using static Market.Domain.Enums.TransportOrderStatus;

namespace Market.Infrastructure.Database.Seeders;

internal static class DemoTransportSeeder
{
    public static async Task SeedAsync(DatabaseContext db, IConfiguration secrets,
        IPasswordHasher<MarketUserEntity> hasher, ICmrFileStorage storage)
    {
        var config = secrets.GetSection("SeedDemo");
        if (!config.Exists())
            return;

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var users = db.Users.IgnoreQueryFilters();
        // Never repurpose existing accounts or recreate an edited or soft-deleted dataset.
        if (await users.AnyAsync(x => x.Email == "dispecer@example.test" || x.Email == "vozac@example.test")
            || await db.Drivers.IgnoreQueryFilters().AnyAsync(x => x.DrivingLicenseNumber == "DEMO-BH-01"))
            return;

        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(now,
            TimeZoneInfo.FindSystemTimeZoneById("Europe/Sarajevo")));

        MarketUserEntity Account(UserRole role, string firstName, string lastName, string email)
        {
            var password = config[$"{role}Password"] ?? "";
            var validator = new InlineValidator<string>();
            validator.RuleFor(x => x).ValidPassword();
            if (!validator.Validate(password).IsValid)
                throw new InvalidOperationException($"SeedDemo:{role}Password is missing or invalid.");

            var user = new MarketUserEntity
            {
                Firstname = firstName, Lastname = lastName, Email = email, Role = role,
                IsEnabled = true
            };
            user.PasswordHash = hasher.HashPassword(user, password);
            db.Users.Add(user);
            return user;
        }

        if (!await users.AnyAsync(x => x.Role == UserRole.Owner))
        {
            if (await users.AnyAsync(x => x.Email == "vlasnik@example.test"))
                throw new InvalidOperationException("Demo owner email is already in use.");
            Account(UserRole.Owner, "Lejla", "Borić", "vlasnik@example.test");
        }
        var dispatcher = Account(UserRole.Dispatcher, "Emir", "Delić", "dispecer@example.test");
        var driverUser = Account(UserRole.Driver, "Adnan", "Šarić", "vozac@example.test");

        const string company = "Drumski Most Demo d.o.o.";
        if (!await db.CompanySettings.IgnoreQueryFilters().AnyAsync())
            db.CompanySettings.Add(new CompanySettingsEntity
            {
                Id = CompanySettingsEntity.Constraints.SingletonId, Name = company,
                Address = "Put tereta 23, Sarajevo", PhoneNumber = "+38733000023", Email = "info@example.test"
            });

        var driver = new DriverEntity { FirstName = driverUser.Firstname, LastName = driverUser.Lastname,
            User = driverUser, DrivingLicenseNumber = "DEMO-BH-01", IsEnabled = true };
        db.Drivers.AddRange(driver,
            new DriverEntity { FirstName = "Selma", LastName = "Hadžić", IsEnabled = true },
            new DriverEntity { FirstName = "Tarik", LastName = "Čolić", IsEnabled = true });

        VehicleEntity Vehicle(string plate, string brand, string model, int days) => new()
        {
            RegistrationPlate = plate, Brand = brand, Model = model,
            RegistrationExpiryDate = today.AddDays(days), IsEnabled = true
        };
        var truck = Vehicle("A23-K-801", "MAN", "TGX", 21);
        var spare = Vehicle("E23-M-802", "Volvo", "FH", 180);
        var expired = Vehicle("T23-J-803", "DAF", "XF", -7);
        string[] plates = [truck.RegistrationPlate, spare.RegistrationPlate, expired.RegistrationPlate];
        if (await db.Vehicles.IgnoreQueryFilters().AnyAsync(x => plates.Contains(x.RegistrationPlate)))
            throw new InvalidOperationException("A demo registration plate is already in use.");
        db.Vehicles.AddRange(truck, spare, expired);

        var categories = await db.ExpenseCategories.Where(x => x.IsEnabled).OrderBy(x => x.Id).ToListAsync();
        var fuel = categories.FirstOrDefault(x => x.Name == "Gorivo");
        var toll = categories.FirstOrDefault(x => x.Name == "Putarina");
        if (fuel == null || toll == null)
            throw new InvalidOperationException("Demo expenses require active Gorivo and Putarina categories.");
        var files = new List<string>();
        try
        {
            var clients = new[]
            {
                new ClientEntity { Name = "Neretva Ambalaža Demo", City = "Mostar", Country = "BiH" },
                new ClientEntity { Name = "Bosna Metal Demo", City = "Zenica", Country = "BiH" },
                new ClientEntity { Name = "Solina Tekstil Demo", City = "Tuzla", Country = "BiH" }
            };
            var names = clients.Select(x => x.Name).ToArray();
            if (await db.Clients.IgnoreQueryFilters().AnyAsync(x => names.Contains(x.Name)))
                throw new InvalidOperationException("A demo client name is already in use.");

            // Routes originate in Sarajevo. Separate departures leave time for the return trip.
            var routes = new[]
            {
                (Lat: 43.3438m, Lon: 17.8078m, Km: 129m, Cargo: "Kartonska ambalaža"),
                (Lat: 44.2034m, Lon: 17.9077m, Km: 74m, Cargo: "Čelični profili"),
                (Lat: 44.5375m, Lon: 18.6735m, Km: 122m, Cargo: "Tekstil u balama")
            };

            async Task Order(int route, int days, TransportOrderStatus status, decimal price,
                CmrReviewStatus? review = null)
            {
                var start = days == 0 ? now.AddMinutes(-45) : now.Date.AddDays(days).AddHours(8);
                var assigned = status is Assigned or InProgress or Completed or Closed;
                var finished = status is Completed or Closed;
                var destination = routes[route];
                var order = new TransportOrderEntity
                {
                    Client = clients[route], CargoDescription = destination.Cargo,
                    LoadingAddress = "Sarajevo, BiH", LoadingLatitude = 43.8563m, LoadingLongitude = 18.4131m,
                    UnloadingAddress = $"{clients[route].City}, BiH", UnloadingLatitude = destination.Lat,
                    UnloadingLongitude = destination.Lon, RouteDistanceKm = destination.Km,
                    PlannedStartAtUtc = start, PlannedEndAtUtc = start.AddHours(4),
                    ActualStartAtUtc = finished || status == InProgress ? start : null,
                    ActualEndAtUtc = finished ? start.AddHours(3) : null,
                    EndingMileageKm = finished ? 185000 + days * 320 : null,
                    Driver = assigned ? driver : null, Vehicle = assigned ? truck : null,
                    Status = status, AgreedPrice = price, CreatedByUser = dispatcher
                };
                db.TransportOrders.Add(order);
                TransportOrderStatus? previous = null;
                void Change(TransportOrderStatus next, DateTime at, MarketUserEntity by)
                {
                    db.TransportStatusHistories.Add(new TransportStatusHistoryEntity
                    {
                        TransportOrder = order, PreviousStatus = previous, NewStatus = next,
                        ChangedByUser = by, ChangedAtUtc = at
                    });
                    previous = next;
                }

                Change(Draft, start.AddDays(-7), dispatcher);
                if (status == Draft) return;
                if (status == Cancelled)
                {
                    Change(Cancelled, start.AddDays(-5), dispatcher);
                    return;
                }
                Change(Planned, start.AddDays(-6), dispatcher);
                if (!assigned) return;
                var assignedAt = start.AddDays(-5);
                Change(Assigned, assignedAt, dispatcher);
                db.TransportAssignmentHistories.Add(new TransportAssignmentHistoryEntity
                {
                    TransportOrder = order, Driver = driver, Vehicle = truck,
                    AssignedByUser = dispatcher, AssignedAtUtc = assignedAt
                });
                if (status == Assigned) return;
                Change(InProgress, start, driverUser);
                if (!finished) return;
                Change(Completed, order.ActualEndAtUtc!.Value, driverUser);

                void Expense(ExpenseCategoryEntity category, decimal amount, string description)
                    => db.TransportExpenses.Add(new TransportExpenseEntity
                    {
                        TransportOrder = order, ExpenseCategory = category, Amount = amount,
                        Description = description, RecordedByUser = dispatcher,
                        ExpenseDate = DateOnly.FromDateTime(start)
                    });
                Expense(fuel, route == 1 ? 68.50m : 112.50m, "Dizel za prijevoz");
                Expense(toll, 17.50m, "Cestarina");
                if (status == Completed && review == null)
                    Expense(fuel, 225m, "Dodatno gorivo za povratak");
                if (review == null) return;

                var upload = start.AddHours(5);
                var decided = review != CmrReviewStatus.PendingReview;
                var bytes = PdfLayout.Render(company, "CMR – demonstracijski primjer", area =>
                    area.Text($"Primalac: {order.Client.Name}\n{order.LoadingAddress} → {order.UnloadingAddress}\n" +
                        $"{start:dd.MM.yyyy.} | {order.CargoDescription}\nVozilo: {truck.RegistrationPlate}\n" +
                        $"Vozač: {driver.FirstName} {driver.LastName}\nNije važeća prijevozna isprava."));
                using var stream = new MemoryStream(bytes);
                var key = await storage.SaveAsync(stream, ".pdf", CancellationToken.None);
                files.Add(key);
                db.CmrDocuments.Add(new CmrDocumentEntity
                {
                    TransportOrder = order, VersionNumber = 1, OriginalFileName = $"CMR-{start:yyyyMMdd}.pdf",
                    StorageKey = key, FileSizeBytes = bytes.Length, ContentType = "application/pdf",
                    UploadedByUser = driverUser, UploadedAtUtc = upload,
                    ReviewStatus = review.Value, ReviewedByUser = decided ? dispatcher : null,
                    ReviewedAtUtc = decided ? upload.AddHours(1) : null,
                    RejectionReason = review == CmrReviewStatus.Rejected ? "Nedostaje potpis primaoca." : null
                });
                if (status == Closed) Change(Closed, upload.AddHours(2), dispatcher);
            }

            await Order(0, -12, Closed, 490m, CmrReviewStatus.Accepted);
            await Order(1, -10, Completed, 310m, CmrReviewStatus.Accepted);
            await Order(2, -8, Completed, 425m, CmrReviewStatus.PendingReview);
            await Order(0, -6, Completed, 130m, CmrReviewStatus.Rejected);
            await Order(1, -4, Completed, 280m);
            await Order(2, 0, InProgress, 440m);
            await Order(0, 2, Assigned, 495m);
            await Order(1, 3, Planned, 320m);
            await Order(2, 4, Draft, 430m);
            await Order(0, -2, Cancelled, 480m);
            await db.SaveChangesAsync();
        }
        catch
        {
            foreach (var key in files)
                await storage.DeleteAsync(key, CancellationToken.None);
            throw;
        }
        // A failed commit acknowledgement does not prove the database rolled back.
        await transaction.CommitAsync();
    }
}
