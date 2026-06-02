using MediatR;

namespace CleanCart.Application.Features.Orders.Commands.PlaceOrder;

/// <summary>
/// Places an order from the user's current cart, reduces stock, and clears the cart.
/// </summary>
public record PlaceOrderCommand(Guid UserId, string ShippingAddress) : IRequest<Guid>;
