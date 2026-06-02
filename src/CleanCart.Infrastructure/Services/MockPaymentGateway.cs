using CleanCart.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace CleanCart.Infrastructure.Services;

/// <summary>
/// Mock payment gateway for testing.
/// - Succeeds for any amount &lt; $10,000
/// - Fails for amounts &gt;= $10,000 (to test error flows)
/// Logs every attempt to the console via ILogger.
/// </summary>
public class MockPaymentGateway : IPaymentGateway
{
    private const decimal FailureThreshold = 10_000m;
    private readonly ILogger<MockPaymentGateway> _logger;

    public MockPaymentGateway(ILogger<MockPaymentGateway> logger)
    {
        _logger = logger;
    }

    public Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[MockPaymentGateway] Processing payment for Order {OrderId} | Customer: {Email} | Amount: ${Amount:F2}",
            request.OrderId, request.CustomerEmail, request.Amount);

        if (request.Amount >= FailureThreshold)
        {
            var reason = $"Amount ${request.Amount:F2} exceeds the mock gateway limit of ${FailureThreshold:F2}.";
            _logger.LogWarning("[MockPaymentGateway] Payment FAILED for Order {OrderId}: {Reason}", request.OrderId, reason);
            return Task.FromResult(PaymentResult.Failure(reason));
        }

        _logger.LogInformation("[MockPaymentGateway] Payment SUCCEEDED for Order {OrderId}", request.OrderId);
        return Task.FromResult(PaymentResult.Success());
    }
}
