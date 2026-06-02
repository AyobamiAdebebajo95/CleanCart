using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Notifications.Commands.MarkNotificationRead;

public class MarkNotificationReadCommandHandler : IRequestHandler<MarkNotificationReadCommand>
{
    private readonly IUserNotificationRepository _repo;

    public MarkNotificationReadCommandHandler(IUserNotificationRepository repo) => _repo = repo;

    public async Task Handle(MarkNotificationReadCommand request, CancellationToken cancellationToken)
    {
        var notification = await _repo.GetByIdAsync(request.NotificationId, cancellationToken)
            ?? throw new KeyNotFoundException($"Notification '{request.NotificationId}' not found.");

        if (notification.UserId != request.UserId)
            throw new UnauthorizedAccessException("You do not own this notification.");

        notification.MarkAsRead();

        // Persist via the repository's own context — no UoW needed for this simple update
        await _repo.SaveAsync(cancellationToken);
    }
}
