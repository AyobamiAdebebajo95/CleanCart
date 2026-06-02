using CleanCart.Domain.Enums;

namespace CleanCart.Application.Interfaces;

/// <summary>
/// Creates persisted in-app notifications for users.
/// Implemented in Infrastructure — keeps Application layer free of EF Core.
/// </summary>
public interface IInAppNotificationService
{
    Task NotifyAsync(
        Guid userId,
        Guid? orderId,
        NotificationType type,
        string title,
        string message,
        CancellationToken cancellationToken = default);
}
