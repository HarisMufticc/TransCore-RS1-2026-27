using Market.Application.Modules.Dashboard.Commands.RegistrationReminders;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Market.Infrastructure.Services;

internal sealed class RegistrationReminderScheduler(
    IServiceScopeFactory scopes, TimeProvider clock, ILogger<RegistrationReminderScheduler> logger)
    : BackgroundService
{
    private static readonly TimeZoneInfo Sarajevo = TimeZoneInfo.FindSystemTimeZoneById("Europe/Sarajevo");

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Catch up on startup, then schedule each local midnight, including DST changes.
        while (!stoppingToken.IsCancellationRequested)
        {
            var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), Sarajevo).DateTime);
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var sender = scope.ServiceProvider.GetRequiredService<ISender>();
                var count = await sender.Send(new CreateRegistrationRemindersCommand(today), stoppingToken);
                logger.LogInformation("Registration reminders completed for {Date}. Created {Count} notifications.",
                    today, count);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Registration reminders failed for {Date}. Retrying in 15 minutes.", today);
                await Task.Delay(TimeSpan.FromMinutes(15), clock, stoppingToken);
                continue;
            }

            var midnight = TimeZoneInfo.ConvertTimeToUtc(today.AddDays(1).ToDateTime(TimeOnly.MinValue), Sarajevo);
            var delay = midnight - clock.GetUtcNow().UtcDateTime;
            if (delay > TimeSpan.Zero)
                await Task.Delay(delay, clock, stoppingToken);
        }
    }
}
