using CleanCart.Domain.Common;
using CleanCart.Domain.Enums;

namespace CleanCart.Domain.Entities;

/// <summary>
/// Immutable record of a status transition on an order.
/// </summary>
public class OrderStatusHistory : BaseEntity
{
    public Guid OrderId { get; private set; }
    public OrderStatus Status { get; private set; }
    public string? Note { get; private set; }
    public DateTime ChangedAt { get; private set; }

    // EF Core constructor
    private OrderStatusHistory() { }

    public OrderStatusHistory(Guid orderId, OrderStatus status, string? note = null)
    {
        OrderId = orderId;
        Status = status;
        Note = note;
        ChangedAt = DateTime.UtcNow;
    }
}
