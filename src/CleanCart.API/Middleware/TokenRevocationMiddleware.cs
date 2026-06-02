using System.IdentityModel.Tokens.Jwt;
using CleanCart.Domain.Interfaces;

namespace CleanCart.API.Middleware;

/// <summary>
/// Checks every authenticated request against the revoked-token store.
/// If the token's JTI has been revoked (logout) the request is rejected with 401.
/// Runs after UseAuthentication so the token is already validated and claims are populated.
/// </summary>
public class TokenRevocationMiddleware
{
    private readonly RequestDelegate _next;

    public TokenRevocationMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, ITokenRevocationRepository revocationRepo)
    {
        // Only check requests that carry a bearer token
        var token = context.Request.Headers.Authorization.FirstOrDefault()
            ?.Replace("Bearer ", string.Empty, StringComparison.OrdinalIgnoreCase);

        if (!string.IsNullOrWhiteSpace(token))
        {
            var handler = new JwtSecurityTokenHandler();
            if (handler.CanReadToken(token))
            {
                var jwt = handler.ReadJwtToken(token);
                var jti = jwt.Id; // the jti claim

                if (!string.IsNullOrWhiteSpace(jti) && await revocationRepo.IsRevokedAsync(jti))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        status = 401,
                        message = "Token has been revoked. Please log in again."
                    });
                    return;
                }
            }
        }

        await _next(context);
    }
}
