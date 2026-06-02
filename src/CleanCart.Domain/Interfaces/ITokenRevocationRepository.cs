namespace CleanCart.Domain.Interfaces;

/// <summary>
/// Manages the revoked-token store used for logout and inactivity enforcement.
/// </summary>
public interface ITokenRevocationRepository
{
    /// <summary>Marks a JTI as revoked.</summary>
    Task RevokeAsync(string jti, Guid userId, DateTime expiresAt, CancellationToken cancellationToken = default);

    /// <summary>Returns true if the given JTI has been revoked.</summary>
    Task<bool> IsRevokedAsync(string jti, CancellationToken cancellationToken = default);

    /// <summary>Deletes all revoked-token rows whose natural expiry has passed.</summary>
    Task PurgeExpiredAsync(CancellationToken cancellationToken = default);
}
