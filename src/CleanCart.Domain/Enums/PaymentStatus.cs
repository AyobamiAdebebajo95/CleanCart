namespace CleanCart.Domain.Enums;

/// <summary>
/// Represents the outcome of a payment attempt.
/// </summary>
public enum PaymentStatus
{
    Pending = 0,
    Success = 1,
    Failed = 2
}
