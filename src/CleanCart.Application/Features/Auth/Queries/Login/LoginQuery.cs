using CleanCart.Application.DTOs;
using MediatR;

namespace CleanCart.Application.Features.Auth.Queries.Login;

/// <summary>
/// Query to authenticate a user and return a JWT token.
/// </summary>
public record LoginQuery(string Email, string Password) : IRequest<AuthTokenDto>;
