using CleanCart.Domain.Entities;
using CleanCart.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CleanCart.Infrastructure.Persistence.Repositories;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _context;

    public CartRepository(AppDbContext context) => _context = context;

    public async Task<Cart?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

    public async Task AddAsync(Cart cart, CancellationToken cancellationToken = default)
        => await _context.Carts.AddAsync(cart, cancellationToken);

    public async Task AddCartItemAsync(CartItem item, CancellationToken cancellationToken = default)
        => await _context.CartItems.AddAsync(item, cancellationToken);

    public void RemoveCartItem(CartItem item)
        => _context.CartItems.Remove(item);

    public void Update(Cart cart) => _context.Carts.Update(cart);
}
