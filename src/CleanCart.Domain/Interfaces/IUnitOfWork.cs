namespace CleanCart.Domain.Interfaces;

/// <summary>
/// Unit of Work — wraps a single database transaction across all repositories.
/// </summary>
public interface IUnitOfWork
{
    IProductRepository Products { get; }
    IOrderRepository Orders { get; }
    IUserRepository Users { get; }
    ICartRepository Carts { get; }
    IPaymentTransactionRepository PaymentTransactions { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
