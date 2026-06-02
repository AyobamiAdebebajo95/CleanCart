using CleanCart.Application.DTOs;
using MediatR;

namespace CleanCart.Application.Features.Users.Queries.GetAllUsers;

/// <summary>
/// Admin query — returns every registered user, optionally filtered by role.
/// </summary>
/// <param name="Role">Optional role filter: "Admin", "Customer", or null for all.</param>
public record GetAllUsersQuery(string? Role = null) : IRequest<IEnumerable<UserDto>>;
