using CleanCart.Application.DTOs;
using MediatR;

namespace CleanCart.Application.Features.Cart.Queries.GetCart;

/// <summary>Returns the current cart for the authenticated user.</summary>
public record GetCartQuery(Guid UserId) : IRequest<CartDto?>;
