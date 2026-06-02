using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Notifications.Queries.GetUnreadCount;

public class GetUnreadCountQueryHandler : IRequestHandler<GetUnreadCountQuery, int>
{
    private readonly IUserNotificationRepository _repo;

    public GetUnreadCountQueryHandler(IUserNotificationRepository repo) => _repo = repo;

    public Task<int> Handle(GetUnreadCountQuery request, CancellationToken cancellationToken)
        => _repo.GetUnreadCountAsync(request.UserId, cancellationToken);
}
