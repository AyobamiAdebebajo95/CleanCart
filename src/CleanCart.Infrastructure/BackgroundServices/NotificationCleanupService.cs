using CleanCart.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CleanCart.Infrastructure.BackgroundServices;

/// <summary>
/// Purges in-app notifications older than 30 days every 24 hours.
/// Keeps the UserNotifications table lean without manual intervention.
/// </summary>
public class NotificationCleanupService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NotificationCleanupService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromHours(24);
    private const int RetentionDays = 30;

    public NotificationCleanupService(
        IServiceScopeFactory scopeFactory,
        ILogger<NotificationCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "[NotificationCleanup] Service started. Purge interval: {Interval}, Retention: {Days} days",
            _interval, RetentionDays);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(_interval, stoppingToken);

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<IUserNotificationRepository>();
                await repo.PurgeOldAsync(RetentionDays, stoppingToken);
                _logger.LogInformation(
                    "[NotificationCleanup] Purged notifications older than {Days} days at {Time}",
                    RetentionDays, DateTime.UtcNow);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "[NotificationCleanup] Error during purge.");
            }
        }
    }
}
