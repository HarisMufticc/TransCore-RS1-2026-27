namespace Market.Application.Modules.Vehicles.Common;

public static class VehicleRegistrationRules
{
    /// <summary>
    /// Checks whether registration covers the transport end date in Europe/Sarajevo.
    /// Registration remains valid throughout its expiry date.
    /// </summary>
    public static bool IsValidForTransport(
        DateOnly registrationExpiryDate,
        DateTime plannedEndAtUtc)
    {
        if (registrationExpiryDate == default)
        {
            return false;
        }

        var businessTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("Europe/Sarajevo");

        var plannedEndUtc = DateTime.SpecifyKind(
            plannedEndAtUtc, DateTimeKind.Utc);

        var plannedEndLocal = TimeZoneInfo.ConvertTimeFromUtc(
            plannedEndUtc, businessTimeZone);

        return registrationExpiryDate >= DateOnly.FromDateTime(plannedEndLocal);
    }
}
