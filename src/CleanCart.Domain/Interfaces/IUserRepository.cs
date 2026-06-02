using CleanCart.Domain.Entities;

namespace CleanCart.Domain.Interfaces;

/// <summary>
/// Repository contract for User persistence.
/// </summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<IEnumerable<User>> GetAllAsync(string? role = null, CancellationToken cancellationToken = default);
}
