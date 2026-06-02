using CleanCart.Domain.Entities;
using CleanCart.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CleanCart.Infrastructure.Persistence.Repositories;

public class PaymentTransactionRepository : IPaymentTransactionRepository
{
    private readonly AppDbContext _context;

    public PaymentTransactionRepository(AppDbContext context) => _context = context;

    public async Task<PaymentTransaction?> GetLatestByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default)
        => await _context.PaymentTransactions
            .Where(t => t.OrderId == orderId)
            .OrderByDescending(t => t.ProcessedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(PaymentTransaction transaction, CancellationToken cancellationToken = default)
        => await _context.PaymentTransactions.AddAsync(transaction, cancellationToken);
}
