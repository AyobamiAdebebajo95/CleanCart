using CleanCart.Domain.Common;

namespace CleanCart.Domain.Events;

/// <summary>
/// Raised when a payment is successfully processed.
/// </summary>
public record PaymentSucceededEvent(Guid OrderId, string CustomerEmail, decimal Amount) : IDomainEvent;
