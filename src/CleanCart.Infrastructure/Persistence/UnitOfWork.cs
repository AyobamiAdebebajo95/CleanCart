using CleanCart.Domain.Interfaces;
using CleanCart.Infrastructure.Persistence.Repositories;

namespace CleanCart.Infrastructure.Persistence;

/// <summary>
/// Concrete Unit of Work. Wraps all repositories and the DbContext SaveChanges call.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IProductRepository Products { get; }
    public IOrderRepository Orders { get; }
    public IUserRepository Users { get; }
    public ICartRepository Carts { get; }
    public IPaymentTransactionRepository PaymentTransactions { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Products = new ProductRepository(context);
        Orders = new OrderRepository(context);
        Users = new UserRepository(context);
        Carts = new CartRepository(context);
        PaymentTransactions = new PaymentTransactionRepository(context);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
