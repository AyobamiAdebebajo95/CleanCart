using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using CleanCart.Application.DTOs;
using CleanCart.Application.Features.Auth.Commands.Logout;
using CleanCart.Application.Features.Auth.Commands.Register;
using CleanCart.Application.Features.Auth.Queries.Login;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanCart.API.Controllers;

/// <summary>
/// Handles user registration, authentication, and logout.
/// </summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Registers a new user account.
    /// </summary>
    /// <remarks>
    /// Use role "Customer" for regular users or "Admin" for admin access.
    /// </remarks>
    /// <response code="201">User registered successfully.</response>
    /// <response code="400">Validation error or email already taken.</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Register), result);
    }

    /// <summary>
    /// Authenticates a user and returns a JWT bearer token (expires in 1 hour).
    /// </summary>
    /// <remarks>
    /// Copy the returned token and paste it into the Swagger Authorize dialog (prefix: Bearer).
    /// Default admin: admin@cleancart.com / Admin123!
    /// </remarks>
    /// <response code="200">Login successful, JWT token returned.</response>
    /// <response code="401">Invalid credentials.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthTokenDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Logs out the current user by revoking their JWT token.
    /// The token is immediately invalidated — any further requests using it will receive 401.
    /// Expired tokens are automatically purged from the database every hour.
    /// </summary>
    /// <response code="204">Logged out successfully.</response>
    /// <response code="401">Not authenticated.</response>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var jti = User.FindFirstValue(JwtRegisteredClaimNames.Jti)
            ?? throw new UnauthorizedAccessException("Token is missing the jti claim.");

        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? throw new UnauthorizedAccessException("Token is missing the user ID claim.");

        var userId = Guid.Parse(userIdClaim);

        // Parse the exp claim to know when this token would have naturally expired
        var expClaim = User.FindFirstValue(JwtRegisteredClaimNames.Exp);
        var expiresAt = expClaim is not null
            ? DateTimeOffset.FromUnixTimeSeconds(long.Parse(expClaim)).UtcDateTime
            : DateTime.UtcNow.AddHours(1);

        await _mediator.Send(new LogoutCommand(jti, userId, expiresAt), cancellationToken);
        return NoContent();
    }
}
