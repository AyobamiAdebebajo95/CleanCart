using System.Security.Claims;
using CleanCart.Application.DTOs;
using CleanCart.Application.Features.Cart.Commands.AddToCart;
using CleanCart.Application.Features.Cart.Commands.RemoveFromCart;
using CleanCart.Application.Features.Cart.Commands.UpdateCartItem;
using CleanCart.Application.Features.Cart.Queries.GetCart;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanCart.API.Controllers;

/// <summary>
/// Manage the authenticated user's shopping cart.
/// </summary>
[ApiController]
[Route("api/cart")]
[Authorize]
[Produces("application/json")]
public class CartController : ControllerBase
{
    private readonly IMediator _mediator;

    public CartController(IMediator mediator) => _mediator = mediator;

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User ID not found in token."));

    /// <summary>
    /// Returns the current user's cart.
    /// </summary>
    /// <response code="200">Cart contents (may be empty).</response>
    [HttpGet]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCart(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCartQuery(CurrentUserId), cancellationToken);
        return Ok(result ?? new CartDto(Guid.Empty, CurrentUserId, [], 0));
    }

    /// <summary>
    /// Adds a product to the cart. If the product is already in the cart, quantity is increased.
    /// </summary>
    /// <response code="204">Item added successfully.</response>
    /// <response code="400">Validation error or insufficient stock.</response>
    [HttpPost("items")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddItem([FromBody] AddToCartRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new AddToCartCommand(CurrentUserId, request.ProductId, request.Quantity), cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Updates the quantity of a specific cart item.
    /// </summary>
    /// <response code="204">Quantity updated.</response>
    /// <response code="404">Cart item not found.</response>
    [HttpPut("items/{cartItemId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateItem(Guid cartItemId, [FromBody] UpdateCartItemRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateCartItemQuantityCommand(CurrentUserId, cartItemId, request.NewQuantity), cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Removes a specific item from the cart.
    /// </summary>
    /// <response code="204">Item removed.</response>
    /// <response code="404">Cart item not found.</response>
    [HttpDelete("items/{cartItemId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveItem(Guid cartItemId, CancellationToken cancellationToken)
    {
        await _mediator.Send(new RemoveFromCartCommand(CurrentUserId, cartItemId), cancellationToken);
        return NoContent();
    }
}

/// <summary>Request body for adding an item to the cart.</summary>
public record AddToCartRequest(Guid ProductId, int Quantity);

/// <summary>Request body for updating cart item quantity.</summary>
public record UpdateCartItemRequest(int NewQuantity);
