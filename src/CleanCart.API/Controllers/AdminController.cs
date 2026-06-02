using CleanCart.Application.DTOs;
using CleanCart.Application.Features.Orders.Commands.UpdateOrderStatus;
using CleanCart.Application.Features.Orders.Queries.GetAllOrders;
using CleanCart.Application.Features.Orders.Queries.GetOrderById;
using CleanCart.Application.Features.Orders.Queries.GetOrderStatus;
using CleanCart.Application.Features.Payments.Commands.ProcessPayment;
using CleanCart.Application.Features.Payments.Queries.GetPaymentStatus;
using CleanCart.Application.Features.Products.Commands.CreateProduct;
using CleanCart.Application.Features.Products.Commands.UpdateInventory;
using CleanCart.Application.Features.Products.Commands.UpdateProduct;
using CleanCart.Application.Features.Reports.Queries.LowStock;
using CleanCart.Application.Features.Reports.Queries.SalesReport;
using CleanCart.Application.Features.Users.Queries.GetAllUsers;
using CleanCart.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanCart.API.Controllers;

/// <summary>
/// Admin-only endpoints for product management, order management, and reports.
/// Requires JWT token with role "Admin".
/// </summary>
[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
[Produces("application/json")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminController(IMediator mediator) => _mediator = mediator;

    // ─── Products ────────────────────────────────────────────────────────────

    /// <summary>Creates a new product.</summary>
    /// <response code="201">Product created. Returns the new product ID.</response>
    [HttpPost("products")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(CreateProduct), new { id }, id);
    }

    /// <summary>Updates an existing product.</summary>
    /// <response code="204">Product updated.</response>
    /// <response code="404">Product not found.</response>
    [HttpPut("products/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] UpdateProductRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateProductCommand(id, request.Name, request.Description, request.Price, request.StockQuantity, request.Category), cancellationToken);
        return NoContent();
    }

    /// <summary>Updates stock quantity for a product.</summary>
    /// <response code="204">Stock updated.</response>
    [HttpPatch("inventory/{productId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateInventory(Guid productId, [FromBody] UpdateInventoryRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateInventoryCommand(productId, request.NewStockQuantity), cancellationToken);
        return NoContent();
    }

    // ─── Orders ──────────────────────────────────────────────────────────────

    /// <summary>Lists all orders (admin view).</summary>
    /// <response code="200">List of all orders.</response>
    [HttpGet("orders")]
    [ProducesResponseType(typeof(IEnumerable<OrderDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllOrders(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllOrdersQuery(), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Returns a single order by ID (admin view — not restricted to the order owner).
    /// </summary>
    /// <response code="200">Order details.</response>
    /// <response code="404">Order not found.</response>
    [HttpGet("orders/{orderId:guid}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrderById(Guid orderId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetOrderByIdQuery(orderId), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Returns the full status history for any order (admin view).
    /// </summary>
    /// <response code="200">Status history.</response>
    /// <response code="404">Order not found.</response>
    [HttpGet("orders/{orderId:guid}/status")]
    [ProducesResponseType(typeof(OrderStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrderStatus(Guid orderId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetOrderStatusQuery(orderId), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Changes the status of an order.
    /// Valid transitions: Pending → Confirmed → Paid → Shipped → Delivered or Cancelled.
    /// </summary>
    /// <response code="204">Status updated.</response>
    /// <response code="404">Order not found.</response>
    [HttpPut("orders/{orderId:guid}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateOrderStatus(Guid orderId, [FromBody] UpdateOrderStatusRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateOrderStatusCommand(orderId, request.NewStatus, request.Note), cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Processes a mock payment for any order (admin override).
    /// Useful for manually triggering payment on behalf of a customer.
    /// Succeeds for orders under $10,000 — fails for $10,000+.
    /// </summary>
    /// <response code="200">Payment processed. Returns the PaymentTransaction ID.</response>
    /// <response code="404">Order not found.</response>
    [HttpPost("orders/{orderId:guid}/process-payment")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ProcessPayment(Guid orderId, CancellationToken cancellationToken)
    {
        var transactionId = await _mediator.Send(new ProcessMockPaymentCommand(orderId), cancellationToken);
        return Ok(transactionId);
    }

    /// <summary>
    /// Returns the latest payment status for any order (admin view).
    /// </summary>
    /// <response code="200">Payment status details.</response>
    /// <response code="404">No payment transaction found for this order.</response>
    [HttpGet("orders/{orderId:guid}/payment-status")]
    [ProducesResponseType(typeof(PaymentStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPaymentStatus(Guid orderId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetPaymentStatusQuery(orderId), cancellationToken);
        return Ok(result);
    }

    // ─── Reports ─────────────────────────────────────────────────────────────

    /// <summary>Returns daily sales totals for the last 30 days (Dapper read side).</summary>
    /// <response code="200">Sales report.</response>
    [HttpGet("reports/sales")]
    [ProducesResponseType(typeof(IEnumerable<DailySalesDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSalesReport(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new SalesReportQuery(), cancellationToken);
        return Ok(result);
    }

    /// <summary>Returns products with stock below the threshold (default: 5 units).</summary>
    /// <response code="200">Low stock products.</response>
    [HttpGet("reports/low-stock")]
    [ProducesResponseType(typeof(IEnumerable<LowStockProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLowStockReport([FromQuery] int threshold = 5, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new LowStockReportQuery(threshold), cancellationToken);
        return Ok(result);
    }

    // ─── Users ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Returns all registered users (Admins and Customers combined).
    /// </summary>
    /// <response code="200">Full user list.</response>
    [HttpGet("users")]
    [ProducesResponseType(typeof(IEnumerable<UserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllUsersQuery(), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Returns all users with the "Customer" role.
    /// </summary>
    /// <response code="200">Customer list.</response>
    [HttpGet("users/customers")]
    [ProducesResponseType(typeof(IEnumerable<UserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllCustomers(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllUsersQuery(Role: "Customer"), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Returns all users with the "Admin" role.
    /// </summary>
    /// <response code="200">Admin list.</response>
    [HttpGet("users/admins")]
    [ProducesResponseType(typeof(IEnumerable<UserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAdmins(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllUsersQuery(Role: "Admin"), cancellationToken);
        return Ok(result);
    }
}

/// <summary>Request body for updating a product.</summary>
public record UpdateProductRequest(string Name, string Description, decimal Price, int StockQuantity, string Category);

/// <summary>Request body for updating inventory stock.</summary>
public record UpdateInventoryRequest(int NewStockQuantity);

/// <summary>Request body for changing order status.</summary>
public record UpdateOrderStatusRequest(OrderStatus NewStatus, string? Note = null);
