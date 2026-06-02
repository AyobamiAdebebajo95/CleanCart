using MediatR;

namespace CleanCart.Application.Features.Cart.Commands.RemoveFromCart;

/// <summary>Removes a specific item from the user's cart.</summary>
public record RemoveFromCartCommand(Guid UserId, Guid CartItemId) : IRequest;
