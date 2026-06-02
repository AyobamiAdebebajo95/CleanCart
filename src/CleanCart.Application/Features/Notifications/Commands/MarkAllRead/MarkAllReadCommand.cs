using MediatR;

namespace CleanCart.Application.Features.Notifications.Commands.MarkAllRead;

/// <summary>Marks all of the authenticated user's notifications as read.</summary>
public record MarkAllReadCommand(Guid UserId) : IRequest;
