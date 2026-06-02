using CleanCart.Domain.Enums;

namespace CleanCart.Domain.Entities;

/// <summary>
/// A persisted in-app notification for a specific user.
/// Created by domain event handlers and queried via the notifications API.
/// </summary>
public class UserNotification
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>The user this notification belongs to.</summary>
    public Guid UserId { get; private set; }

    /// <summary>The order this notification relates to (nullable for non-order events).</summary>
    public Guid? OrderId { get; private set; }

    public NotificationType Type { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;

    public bool IsRead { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ReadAt { get; private set; }

    // EF Core constructor
    private UserNotification() { }

    public UserNotification(Guid userId, Guid? orderId, NotificationType type, string title, string message)
    {
        UserId = userId;
        OrderId = orderId;
        Type = type;
        Title = title;
        Message = message;
        IsRead = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsRead()
    {
        IsRead = true;
        ReadAt = DateTime.UtcNow;
    }
}
