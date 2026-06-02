namespace CleanCart.Domain.Entities;

/// <summary>
/// Stores the JTI (JWT ID) of tokens that have been explicitly revoked via logout.
/// The cleanup background service removes entries older than the JWT expiry window
/// so this table stays small.
/// </summary>
public class RevokedToken
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>The unique JWT ID claim (jti) from the token.</summary>
    public string Jti { get; private set; } = string.Empty;

    /// <summary>The user who owned the token — useful for audit queries.</summary>
    public Guid UserId { get; private set; }

    /// <summary>When the token was revoked (logout time).</summary>
    public DateTime RevokedAt { get; private set; }

    /// <summary>When the token would have naturally expired — used by the cleanup job.</summary>
    public DateTime ExpiresAt { get; private set; }

    private RevokedToken() { }

    public RevokedToken(string jti, Guid userId, DateTime expiresAt)
    {
        Jti = jti;
        UserId = userId;
        RevokedAt = DateTime.UtcNow;
        ExpiresAt = expiresAt;
    }
}
