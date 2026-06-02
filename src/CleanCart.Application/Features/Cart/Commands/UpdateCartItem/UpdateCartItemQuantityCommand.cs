using MediatR;

namespace CleanCart.Application.Features.Cart.Commands.UpdateCartItem;

/// <summary>Updates the quantity of a specific cart item.</summary>
public record UpdateCartItemQuantityCommand(Guid UserId, Guid CartItemId, int NewQuantity) : IRequest;
