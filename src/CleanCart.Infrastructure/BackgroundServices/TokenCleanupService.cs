using CleanCart.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CleanCart.Infrastructure.BackgroundServices;

/// <summary>
/// Hosted background service that periodically purges expired revoked-token rows.
/// Runs every hour by default — matches the JWT lifetime so the table never grows
/// beyond one hour's worth of logout events.
/// </summary>
public class TokenCleanupService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TokenCleanupService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromHours(1);

    public TokenCleanupService(IServiceScopeFactory scopeFactory, ILogger<TokenCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("[TokenCleanup] Service started. Purge interval: {Interval}", _interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(_interval, stoppingToken);

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<ITokenRevocationRepository>();
                await repo.PurgeExpiredAsync(stoppingToken);
                _logger.LogInformation("[TokenCleanup] Expired revoked tokens purged at {Time}", DateTime.UtcNow);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "[TokenCleanup] Error during purge.");
            }
        }
    }
}
