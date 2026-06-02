using MediatR;

namespace CleanCart.Application.Features.Notifications.Queries.GetUnreadCount;

/// <summary>Lightweight query for the notification badge count.</summary>
public record GetUnreadCountQuery(Guid UserId) : IRequest<int>;
