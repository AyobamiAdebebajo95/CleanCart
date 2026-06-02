using MediatR;

namespace CleanCart.Application.Features.Cart.Commands.AddToCart;

/// <summary>Adds a product to the authenticated user's cart.</summary>
public record AddToCartCommand(Guid UserId, Guid ProductId, int Quantity) : IRequest;
