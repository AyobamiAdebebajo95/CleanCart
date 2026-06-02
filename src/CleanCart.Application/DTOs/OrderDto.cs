using CleanCart.Domain.Enums;

namespace CleanCart.Application.DTOs;

/// <summary>DTO for order read operations.</summary>
public record OrderDto(
    Guid Id,
    string OrderNumber,
    Guid UserId,
    string CustomerEmail,
    string ShippingAddress,
    OrderStatus Status,
    decimal TotalAmount,
    IReadOnlyList<OrderItemDto> Items,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

/// <summary>DTO for an individual order line item.</summary>
public record OrderItemDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity
);

/// <summary>DTO for order status tracking.</summary>
public record OrderStatusDto(
    Guid OrderId,
    string OrderNumber,
    OrderStatus CurrentStatus,
    IReadOnlyList<OrderStatusHistoryDto> History,
    DateTime LastUpdated
);

/// <summary>DTO for a single status history entry.</summary>
public record OrderStatusHistoryDto(OrderStatus Status, string? Note, DateTime ChangedAt);
