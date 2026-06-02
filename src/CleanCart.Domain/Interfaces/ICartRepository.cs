using CleanCart.Domain.Entities;

namespace CleanCart.Domain.Interfaces;

/// <summary>
/// Repository contract for Cart persistence.
/// </summary>
public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task AddAsync(Cart cart, CancellationToken cancellationToken = default);
    Task AddCartItemAsync(CartItem item, CancellationToken cancellationToken = default);
    void RemoveCartItem(CartItem item);
    void Update(Cart cart);
}
