using CleanCart.Domain.Entities;

namespace CleanCart.Domain.Interfaces;

/// <summary>
/// Repository contract for Product persistence operations.
/// Defined in Domain so Application can depend on it without knowing the implementation.
/// </summary>
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
    void Update(Product product);
    void Delete(Product product);
}
