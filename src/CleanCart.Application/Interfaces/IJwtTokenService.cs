using CleanCart.Domain.Entities;

namespace CleanCart.Application.Interfaces;

/// <summary>
/// Generates JWT tokens for authenticated users.
/// </summary>
public interface IJwtTokenService
{
    string GenerateToken(User user);
}
