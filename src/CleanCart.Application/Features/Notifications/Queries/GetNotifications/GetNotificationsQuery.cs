using CleanCart.Application.DTOs;
using MediatR;

namespace CleanCart.Application.Features.Notifications.Queries.GetNotifications;

/// <summary>
/// Returns the authenticated user's in-app notifications, newest first.
/// </summary>
public record GetNotificationsQuery(Guid UserId, int Page = 1, int PageSize = 20)
    : IRequest<NotificationPageDto>;
