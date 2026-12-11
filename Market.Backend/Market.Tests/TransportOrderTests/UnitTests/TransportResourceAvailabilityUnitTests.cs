using Market.Application.Common.Exceptions;
using Market.Application.Modules.TransportOrders.Common;
using Market.Domain.Entities.Transport;
using Market.Domain.Enums;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.TransportOrderTests.UnitTests;

public class TransportResourceAvailabilityUnitTests
{
	private readonly FakeTimeProvider _time = new();

	private DatabaseContext GetInMemoryDbContext()
	{
		var options = new DbContextOptionsBuilder<DatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString())
			.Options;

		return new DatabaseContext(options, _time);
	}

	private static DateTime AtHour(int hour)
	{
		return new DateTime(
			2026, 12, 15, hour, 0, 0,
			DateTimeKind.Utc);
	}

	private static async Task AddExistingOrderAsync(
	DatabaseContext context,
	TransportOrderStatus status = TransportOrderStatus.Assigned,
	bool isDeleted = false)
	{
		var order = new TransportOrderEntity
		{
			Id = 1,
			ClientId = 1,
			DriverId = 1,
			VehicleId = 1,
			CreatedByUserId = 1,

			CargoDescription = "Test cargo",
			LoadingAddress = "Travnik",
			UnloadingAddress = "Sarajevo",

			PlannedStartAtUtc = AtHour(8),
			PlannedEndAtUtc = AtHour(12),

			AgreedPrice = 500m,
			Status = status
		};

		context.TransportOrders.Add(order);

		await context.SaveChangesAsync();

		if (isDeleted)
		{
			context.TransportOrders.Remove(order);
			await context.SaveChangesAsync();
		}
	}
	[Fact]
	public async Task EnsureResourcesAvailableAsync_OverlappingDriver_ThrowsConflict()
	{
		// Arrange
		using var context = GetInMemoryDbContext();

		await AddExistingOrderAsync(context);

		// Act + Assert
		var exception = await Assert.ThrowsAsync<MarketConflictException>(
			() => TransportResourceAvailabilityRules
				.EnsureResourcesAvailableAsync(
					context,
					excludedOrderId: 2,
					driverId: 1,
					vehicleId: 2,
					plannedStartAtUtc: AtHour(10),
					plannedEndAtUtc: AtHour(14),
					ct: CancellationToken.None));

		Assert.Equal(
			"Odabrani vozač je zauzet u planiranom periodu.",
			exception.Message);
	}
	[Fact]
	public async Task EnsureResourcesAvailableAsync_NonOverlappingPeriod_DoesNotThrow()
	{
		// Arrange
		using var context = GetInMemoryDbContext();

		await AddExistingOrderAsync(context);

		// Act
		var exception = await Record.ExceptionAsync(
			() => TransportResourceAvailabilityRules
				.EnsureResourcesAvailableAsync(
					context,
					excludedOrderId: 2,
					driverId: 1,
					vehicleId: 1,
					plannedStartAtUtc: AtHour(14),
					plannedEndAtUtc: AtHour(18),
					ct: CancellationToken.None));

		// Assert
		Assert.Null(exception);
	}
	[Fact]
	public async Task EnsureResourcesAvailableAsync_OverlappingVehicle_ThrowsConflict()
	{
		// Arrange
		using var context = GetInMemoryDbContext();

		await AddExistingOrderAsync(context);

		// Act + Assert
		var exception = await Assert.ThrowsAsync<MarketConflictException>(
			() => TransportResourceAvailabilityRules
				.EnsureResourcesAvailableAsync(
					context,
					excludedOrderId: 2,
					driverId: 2,
					vehicleId: 1,
					plannedStartAtUtc: AtHour(10),
					plannedEndAtUtc: AtHour(14),
					ct: CancellationToken.None));

		Assert.Equal(
			"Odabrano vozilo je zauzeto u planiranom periodu.",
			exception.Message);
	}
	[Theory]
	[InlineData(6, 10, true)]
	[InlineData(10, 14, true)]
	[InlineData(8, 12, true)]
	[InlineData(9, 11, true)]
	[InlineData(6, 14, true)]
	[InlineData(6, 8, false)]
	[InlineData(12, 14, false)]
	[InlineData(14, 16, false)]
	[InlineData(4, 6, false)]
	public async Task EnsureResourcesAvailableAsync_VariousIntervals_ReturnsExpectedResult(
	int startHour,
	int endHour,
	bool expectedConflict)
	{
		// Arrange
		using var context = GetInMemoryDbContext();

		await AddExistingOrderAsync(context);

		// Act
		var exception = await Record.ExceptionAsync(
			() => TransportResourceAvailabilityRules
				.EnsureResourcesAvailableAsync(
					context,
					excludedOrderId: 2,
					driverId: 1,
					vehicleId: 1,
					plannedStartAtUtc: AtHour(startHour),
					plannedEndAtUtc: AtHour(endHour),
					ct: CancellationToken.None));

		// Assert
		if (expectedConflict)
		{
			Assert.IsType<MarketConflictException>(exception);

			Assert.Equal(
				"Odabrani vozač je zauzet u planiranom periodu.",
				exception!.Message);
		}
		else
		{
			Assert.Null(exception);
		}
	}
	[Theory]
	[InlineData(TransportOrderStatus.Draft, false)]
	[InlineData(TransportOrderStatus.Planned, false)]
	[InlineData(TransportOrderStatus.Assigned, true)]
	[InlineData(TransportOrderStatus.InProgress, true)]
	[InlineData(TransportOrderStatus.Completed, false)]
	[InlineData(TransportOrderStatus.Closed, false)]
	[InlineData(TransportOrderStatus.Cancelled, false)]
	public async Task EnsureResourcesAvailableAsync_VariousStatuses_ReturnsExpectedResult(
	TransportOrderStatus status,
	bool expectedConflict)
	{
		// Arrange
		using var context = GetInMemoryDbContext();

		await AddExistingOrderAsync(context, status);

		// Act
		var exception = await Record.ExceptionAsync(
			() => TransportResourceAvailabilityRules
				.EnsureResourcesAvailableAsync(
					context,
					excludedOrderId: 2,
					driverId: 1,
					vehicleId: 1,
					plannedStartAtUtc: AtHour(10),
					plannedEndAtUtc: AtHour(14),
					ct: CancellationToken.None));

		// Assert
		if (expectedConflict)
		{
			Assert.IsType<MarketConflictException>(exception);
		}
		else
		{
			Assert.Null(exception);
		}
	}
	[Fact]
	public async Task EnsureResourcesAvailableAsync_DeletedOrder_DoesNotThrow()
	{
		// Arrange
		using var context = GetInMemoryDbContext();

		await AddExistingOrderAsync(context, isDeleted: true);

		// Act
		var exception = await Record.ExceptionAsync(
			() => TransportResourceAvailabilityRules
				.EnsureResourcesAvailableAsync(
					context,
					excludedOrderId: 2,
					driverId: 1,
					vehicleId: 1,
					plannedStartAtUtc: AtHour(10),
					plannedEndAtUtc: AtHour(14),
					ct: CancellationToken.None));

		// Assert
		Assert.Null(exception);
	}
	[Fact]
	public async Task EnsureResourcesAvailableAsync_SameOrder_DoesNotThrow()
	{
		// Arrange
		using var context = GetInMemoryDbContext();

		await AddExistingOrderAsync(context);

		// Act
		var exception = await Record.ExceptionAsync(
			() => TransportResourceAvailabilityRules
				.EnsureResourcesAvailableAsync(
					context,
					excludedOrderId: 1,
					driverId: 1,
					vehicleId: 1,
					plannedStartAtUtc: AtHour(8),
					plannedEndAtUtc: AtHour(12),
					ct: CancellationToken.None));

		// Assert
		Assert.Null(exception);
	}
	[Fact]
	public async Task EnsureResourcesAvailableAsync_DifferentResources_DoesNotThrow()
	{
		// Arrange
		using var context = GetInMemoryDbContext();

		await AddExistingOrderAsync(context);

		// Act
		var exception = await Record.ExceptionAsync(
			() => TransportResourceAvailabilityRules
				.EnsureResourcesAvailableAsync(
					context,
					excludedOrderId: 2,
					driverId: 2,
					vehicleId: 2,
					plannedStartAtUtc: AtHour(8),
					plannedEndAtUtc: AtHour(12),
					ct: CancellationToken.None));

		// Assert
		Assert.Null(exception);
	}
}