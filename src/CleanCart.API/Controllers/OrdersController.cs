using System.Security.Claims;
using CleanCart.Application.DTOs;
using CleanCart.Application.Features.Orders.Commands.PlaceOrder;
using CleanCart.Application.Features.Orders.Queries.GetOrderById;
using CleanCart.Application.Features.Orders.Queries.GetOrderStatus;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanCart.API.Controllers;

/// <summary>
/// Place and track orders.
/// </summary>
[ApiController]
[Route("api/orders")]
[Authorize]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator) => _mediator = mediator;

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException());

    /// <summary>
    /// Places an order from the current cart. Reduces stock and clears the cart.
    /// </summary>
    /// <response code="201">Order placed. Returns the new order ID.</response>
    /// <response code="400">Cart is empty or stock insufficient.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderRequest request, CancellationToken cancellationToken)
    {
        var orderId = await _mediator.Send(new PlaceOrderCommand(CurrentUserId, request.ShippingAddress), cancellationToken);
        return CreatedAtAction(nameof(GetOrder), new { orderId }, orderId);
    }

    /// <summary>
    /// Returns a single order by ID.
    /// </summary>
    /// <response code="200">Order details.</response>
    /// <response code="404">Order not found.</response>
    [HttpGet("{orderId:guid}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrder(Guid orderId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetOrderByIdQuery(orderId), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Returns the full status history for an order.
    /// </summary>
    /// <response code="200">Status history.</response>
    /// <response code="404">Order not found.</response>
    [HttpGet("{orderId:guid}/status")]
    [ProducesResponseType(typeof(OrderStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrderStatus(Guid orderId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetOrderStatusQuery(orderId), cancellationToken);
        return Ok(result);
    }
}

/// <summary>Request body for placing an order.</summary>
public record PlaceOrderRequest(string ShippingAddress);
