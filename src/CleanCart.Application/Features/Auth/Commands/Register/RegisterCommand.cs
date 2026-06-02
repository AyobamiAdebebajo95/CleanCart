using CleanCart.Application.DTOs;
using MediatR;

namespace CleanCart.Application.Features.Auth.Commands.Register;

/// <summary>
/// Command to register a new user account.
/// </summary>
public record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string Role = "Customer"
) : IRequest<UserDto>;
