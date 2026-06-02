using CleanCart.Application.Interfaces;
using CleanCart.Domain.Enums;
using CleanCart.Domain.Events;
using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Notifications.EventHandlers;

/// <summary>
/// Handles PaymentSucceededEvent:
/// 1. Sends a mock payment receipt email.
/// 2. Persists an in-app notification.
/// </summary>
public class PaymentSucceededEventHandler : INotificationHandler<PaymentSucceededEvent>
{
    private readonly INotificationService _notificationService;
    private readonly IInAppNotificationService _inApp;
    private readonly IUnitOfWork _unitOfWork;

    public PaymentSucceededEventHandler(
        INotificationService notificationService,
        IInAppNotificationService inApp,
        IUnitOfWork unitOfWork)
    {
        _notificationService = notificationService;
        _inApp = inApp;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(PaymentSucceededEvent notification, CancellationToken cancellationToken)
    {
        var title = "Payment Received";
        var message = $"Payment of ${notification.Amount:F2} received. Thank you!";

        await _notificationService.SendEmailAsync(
            notification.CustomerEmail, title, message, cancellationToken);

        var user = await _unitOfWork.Users.GetByEmailAsync(notification.CustomerEmail, cancellationToken);
        if (user is null) return;

        await _inApp.NotifyAsync(
            user.Id,
            notification.OrderId,
            NotificationType.PaymentSucceeded,
            title,
            message,
            cancellationToken);
    }
}
