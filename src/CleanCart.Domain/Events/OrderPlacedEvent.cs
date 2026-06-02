using CleanCart.Domain.Common;

namespace CleanCart.Domain.Events;

/// <summary>
/// Raised when a new order is successfully placed.
/// </summary>
public record OrderPlacedEvent(Guid OrderId, string CustomerEmail, decimal TotalAmount) : IDomainEvent;
