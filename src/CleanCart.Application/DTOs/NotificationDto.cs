using CleanCart.Domain.Enums;

namespace CleanCart.Application.DTOs;

/// <summary>DTO for a single in-app notification.</summary>
public record NotificationDto(
    Guid Id,
    Guid? OrderId,
    NotificationType Type,
    string Title,
    string Message,
    bool IsRead,
    DateTime CreatedAt,
    DateTime? ReadAt
);

/// <summary>Paginated notification list with unread badge count.</summary>
public record NotificationPageDto(
    IReadOnlyList<NotificationDto> Items,
    int TotalCount,
    int UnreadCount,
    int Page,
    int PageSize
);
