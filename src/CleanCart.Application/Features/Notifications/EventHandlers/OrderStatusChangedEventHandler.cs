using CleanCart.Application.Interfaces;
using CleanCart.Domain.Enums;
using CleanCart.Domain.Events;
using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Notifications.EventHandlers;

/// <summary>
/// Handles OrderStatusChangedEvent:
/// 1. Sends a mock email via INotificationService (logged to console).
/// 2. Persists an in-app notification so the user can poll it via GET /api/notifications.
/// </summary>
public class OrderStatusChangedEventHandler : INotificationHandler<OrderStatusChangedEvent>
{
    private readonly INotificationService _notificationService;
    private readonly IInAppNotificationService _inApp;
    private readonly IUnitOfWork _unitOfWork;

    public OrderStatusChangedEventHandler(
        INotificationService notificationService,
        IInAppNotificationService inApp,
        IUnitOfWork unitOfWork)
    {
        _notificationService = notificationService;
        _inApp = inApp;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(OrderStatusChangedEvent notification, CancellationToken cancellationToken)
    {
        var statusLabel = notification.NewStatus.ToString();
        var title = $"Order Status: {statusLabel}";
        var message = $"Your order status has been updated to {statusLabel}.";

        // Mock email log
        await _notificationService.SendEmailAsync(
            notification.CustomerEmail, title, message, cancellationToken);

        // Resolve the user ID from email so we can store the in-app notification
        var user = await _unitOfWork.Users.GetByEmailAsync(notification.CustomerEmail, cancellationToken);
        if (user is null) return;

        await _inApp.NotifyAsync(
            user.Id,
            notification.OrderId,
            NotificationType.OrderStatusChanged,
            title,
            message,
            cancellationToken);
    }
}
