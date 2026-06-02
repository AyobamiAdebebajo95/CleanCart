using MediatR;

namespace CleanCart.Application.Features.Notifications.Commands.MarkNotificationRead;

/// <summary>Marks a single notification as read.</summary>
public record MarkNotificationReadCommand(Guid NotificationId, Guid UserId) : IRequest;
