using CleanCart.Domain.Entities;
using CleanCart.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CleanCart.Infrastructure.Persistence.Repositories;

public class TokenRevocationRepository : ITokenRevocationRepository
{
    private readonly AppDbContext _context;

    public TokenRevocationRepository(AppDbContext context) => _context = context;

    public async Task RevokeAsync(string jti, Guid userId, DateTime expiresAt, CancellationToken cancellationToken = default)
    {
        // Idempotent — ignore if already revoked
        if (!await _context.RevokedTokens.AnyAsync(t => t.Jti == jti, cancellationToken))
        {
            await _context.RevokedTokens.AddAsync(new RevokedToken(jti, userId, expiresAt), cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public Task<bool> IsRevokedAsync(string jti, CancellationToken cancellationToken = default)
        => _context.RevokedTokens.AnyAsync(t => t.Jti == jti, cancellationToken);

    public async Task PurgeExpiredAsync(CancellationToken cancellationToken = default)
    {
        var cutoff = DateTime.UtcNow;
        var expired = await _context.RevokedTokens
            .Where(t => t.ExpiresAt <= cutoff)
            .ToListAsync(cancellationToken);

        if (expired.Count > 0)
        {
            _context.RevokedTokens.RemoveRange(expired);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
