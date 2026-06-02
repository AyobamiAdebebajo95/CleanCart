using CleanCart.Application.Interfaces;
using CleanCart.Domain.Enums;
using CleanCart.Domain.Events;
using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Notifications.EventHandlers;

/// <summary>
/// Handles OrderPlacedEvent:
/// 1. Sends a mock confirmation email.
/// 2. Persists an in-app notification.
/// </summary>
public class OrderPlacedEventHandler : INotificationHandler<OrderPlacedEvent>
{
    private readonly INotificationService _notificationService;
    private readonly IInAppNotificationService _inApp;
    private readonly IUnitOfWork _unitOfWork;

    public OrderPlacedEventHandler(
        INotificationService notificationService,
        IInAppNotificationService inApp,
        IUnitOfWork unitOfWork)
    {
        _notificationService = notificationService;
        _inApp = inApp;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(OrderPlacedEvent notification, CancellationToken cancellationToken)
    {
        var title = "Order Confirmed";
        var message = $"Your order has been placed successfully. Total: ${notification.TotalAmount:F2}";

        await _notificationService.SendEmailAsync(
            notification.CustomerEmail, title, message, cancellationToken);

        var user = await _unitOfWork.Users.GetByEmailAsync(notification.CustomerEmail, cancellationToken);
        if (user is null) return;

        await _inApp.NotifyAsync(
            user.Id,
            notification.OrderId,
            NotificationType.OrderPlaced,
            title,
            message,
            cancellationToken);
    }
}
