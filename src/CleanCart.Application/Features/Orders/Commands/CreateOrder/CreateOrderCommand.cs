using MediatR;

namespace CleanCart.Application.Features.Orders.Commands.CreateOrder;

/// <summary>
/// Command to place a new order.
/// </summary>
public record CreateOrderCommand(
    string CustomerEmail,
    IReadOnlyList<OrderLineItem> Items
) : IRequest<Guid>;

/// <summary>
/// Represents a single line item in the create-order request.
/// </summary>
public record OrderLineItem(Guid ProductId, int Quantity);
