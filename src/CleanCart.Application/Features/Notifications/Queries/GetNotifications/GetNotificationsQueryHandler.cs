using CleanCart.Application.DTOs;
using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Notifications.Queries.GetNotifications;

public class GetNotificationsQueryHandler : IRequestHandler<GetNotificationsQuery, NotificationPageDto>
{
    private readonly IUserNotificationRepository _repo;

    public GetNotificationsQueryHandler(IUserNotificationRepository repo) => _repo = repo;

    public async Task<NotificationPageDto> Handle(GetNotificationsQuery request, CancellationToken cancellationToken)
    {
        var items = await _repo.GetByUserIdAsync(request.UserId, request.Page, request.PageSize, cancellationToken);
        var unreadCount = await _repo.GetUnreadCountAsync(request.UserId, cancellationToken);

        var dtos = items.Select(n => new NotificationDto(
            n.Id, n.OrderId, n.Type, n.Title, n.Message, n.IsRead, n.CreatedAt, n.ReadAt
        )).ToList();

        return new NotificationPageDto(dtos, dtos.Count, unreadCount, request.Page, request.PageSize);
    }
}
