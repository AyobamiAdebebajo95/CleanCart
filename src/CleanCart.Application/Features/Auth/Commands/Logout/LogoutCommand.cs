using MediatR;

namespace CleanCart.Application.Features.Auth.Commands.Logout;

/// <summary>
/// Revokes the current JWT so it cannot be reused even before natural expiry.
/// </summary>
/// <param name="Jti">The jti claim from the bearer token.</param>
/// <param name="UserId">The authenticated user's ID.</param>
/// <param name="TokenExpiresAt">The exp claim converted to UTC DateTime.</param>
public record LogoutCommand(string Jti, Guid UserId, DateTime TokenExpiresAt) : IRequest;
