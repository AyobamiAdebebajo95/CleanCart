using CleanCart.Application.Interfaces;
using CleanCart.Domain.Entities;
using CleanCart.Domain.Enums;
using CleanCart.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace CleanCart.Infrastructure.Services;

/// <summary>
/// Persists in-app notifications to the database so users can poll them via the API.
/// </summary>
public class InAppNotificationService : IInAppNotificationService
{
    private readonly IUserNotificationRepository _repo;
    private readonly ILogger<InAppNotificationService> _logger;

    public InAppNotificationService(
        IUserNotificationRepository repo,
        ILogger<InAppNotificationService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task NotifyAsync(
        Guid userId,
        Guid? orderId,
        NotificationType type,
        string title,
        string message,
        CancellationToken cancellationToken = default)
    {
        var notification = new UserNotification(userId, orderId, type, title, message);
        await _repo.AddAsync(notification, cancellationToken);
        await _repo.SaveAsync(cancellationToken);

        _logger.LogInformation(
            "[InAppNotification] UserId={UserId} | Type={Type} | Title={Title}",
            userId, type, title);
    }
}
