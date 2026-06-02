using CleanCart.Domain.Common;
using CleanCart.Domain.Enums;

namespace CleanCart.Domain.Entities;

/// <summary>
/// Records the outcome of a payment attempt against an order.
/// </summary>
public class PaymentTransaction : BaseEntity
{
    public Guid OrderId { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime ProcessedAt { get; private set; }

    // EF Core constructor
    private PaymentTransaction() { }

    public PaymentTransaction(Guid orderId, decimal amount, PaymentStatus status, string? failureReason = null)
    {
        OrderId = orderId;
        Amount = amount;
        Status = status;
        FailureReason = failureReason;
        ProcessedAt = DateTime.UtcNow;
    }
}
