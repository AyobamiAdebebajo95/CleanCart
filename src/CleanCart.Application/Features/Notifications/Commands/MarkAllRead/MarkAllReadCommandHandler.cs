using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Notifications.Commands.MarkAllRead;

public class MarkAllReadCommandHandler : IRequestHandler<MarkAllReadCommand>
{
    private readonly IUserNotificationRepository _repo;

    public MarkAllReadCommandHandler(IUserNotificationRepository repo) => _repo = repo;

    public Task Handle(MarkAllReadCommand request, CancellationToken cancellationToken)
        => _repo.MarkAllReadAsync(request.UserId, cancellationToken);
}
