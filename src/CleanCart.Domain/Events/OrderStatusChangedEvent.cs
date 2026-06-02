using CleanCart.Domain.Common;
using CleanCart.Domain.Enums;

namespace CleanCart.Domain.Events;

/// <summary>
/// Raised whenever an order's status changes.
/// </summary>
public record OrderStatusChangedEvent(Guid OrderId, string CustomerEmail, OrderStatus NewStatus) : IDomainEvent;
