using CleanCart.Domain.Entities;

namespace CleanCart.Domain.Interfaces;

/// <summary>
/// Repository contract for PaymentTransaction persistence.
/// </summary>
public interface IPaymentTransactionRepository
{
    Task<PaymentTransaction?> GetLatestByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task AddAsync(PaymentTransaction transaction, CancellationToken cancellationToken = default);
}
