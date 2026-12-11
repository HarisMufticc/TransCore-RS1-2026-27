using Market.Application.Modules.Vehicles.Common;

namespace Market.Tests.VehicleTests.UnitTests;

public class VehicleRegistrationUnitTests
{
    [Theory]
    [InlineData(14, false)]
    [InlineData(15, true)]
    [InlineData(16, true)]
    public void IsValidForTransport_ExpiryBeforeOnOrAfterEndDate_ReturnsExpectedResult(
        int expiryDay, bool expected)
    {
        // Arrange
        var expiryDate = new DateOnly(2026, 1, expiryDay);
        var plannedEnd = new DateTime(2026, 1, 15, 12, 0, 0, DateTimeKind.Utc);

        // Act
        var actual = VehicleRegistrationRules.IsValidForTransport(expiryDate, plannedEnd);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void IsValidForTransport_DefaultExpiryDate_ReturnsFalse()
    {
        // Arrange
        var expiryDate = default(DateOnly);
        var plannedEnd = new DateTime(2026, 1, 15, 12, 0, 0, DateTimeKind.Utc);

        // Act
        var actual = VehicleRegistrationRules.IsValidForTransport(expiryDate, plannedEnd);

        // Assert
        Assert.False(actual);
    }

    [Theory]
    [InlineData(1, 22, 59, 59, true)]
    [InlineData(1, 23, 0, 0, false)]
    [InlineData(1, 23, 0, 1, false)]
    [InlineData(7, 21, 59, 59, true)]
    [InlineData(7, 22, 0, 0, false)]
    [InlineData(7, 22, 0, 1, false)]
    [InlineData(1, 22, 30, 0, true)]
    [InlineData(7, 22, 30, 0, false)]
    public void IsValidForTransport_WinterAndSummerMidnight_ReturnsExpectedResult(
        int month, int hour, int minute, int second, bool expected)
    {
        // Arrange
        var expiryDate = new DateOnly(2026, month, 15);
        var plannedEnd = new DateTime(2026, month, 15, hour, minute, second, DateTimeKind.Utc);

        // Act
        var actual = VehicleRegistrationRules.IsValidForTransport(expiryDate, plannedEnd);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(2026, 1, 31, 23, 2026, 1, 31, false)]
    [InlineData(2026, 1, 31, 23, 2026, 2, 1, true)]
    [InlineData(2026, 7, 31, 22, 2026, 7, 31, false)]
    [InlineData(2026, 7, 31, 22, 2026, 8, 1, true)]
    [InlineData(2026, 12, 31, 23, 2026, 12, 31, false)]
    [InlineData(2026, 12, 31, 23, 2027, 1, 1, true)]
    public void IsValidForTransport_LocalMonthOrYearRollover_ReturnsExpectedResult(
        int year, int month, int day, int hour,
        int expiryYear, int expiryMonth, int expiryDay, bool expected)
    {
        // Arrange
        var expiryDate = new DateOnly(expiryYear, expiryMonth, expiryDay);
        var plannedEnd = new DateTime(year, month, day, hour, 0, 0, DateTimeKind.Utc);

        // Act
        var actual = VehicleRegistrationRules.IsValidForTransport(expiryDate, plannedEnd);

        // Assert
        Assert.Equal(expected, actual);
    }
}
