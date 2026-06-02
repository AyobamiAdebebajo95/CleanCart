namespace CleanCart.Application.Interfaces;

/// <summary>
/// Abstraction for payment processing. Implemented by mock or real gateways in Infrastructure.
/// </summary>
public interface IPaymentGateway
{
    /// <summary>
    /// Processes a payment request and returns the result.
    /// </summary>
    Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request, CancellationToken cancellationToken = default);
}

/// <summary>
/// Encapsulates the data needed to process a payment.
/// </summary>
public record PaymentRequest(Guid OrderId, string CustomerEmail, decimal Amount);

/// <summary>
/// Represents the outcome of a payment attempt.
/// </summary>
public record PaymentResult(bool IsSuccess, string? FailureReason = null)
{
    public static PaymentResult Success() => new(true);
    public static PaymentResult Failure(string reason) => new(false, reason);
}
