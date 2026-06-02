using System.Security.Claims;
using CleanCart.Application.DTOs;
using CleanCart.Application.Features.Payments.Commands.ProcessPayment;
using CleanCart.Application.Features.Payments.Queries.GetPaymentStatus;
using CleanCart.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanCart.API.Controllers;

/// <summary>
/// Process and query mock payments.
/// Customers may only process and view payments for their own orders.
/// Admins use /api/admin/orders/{orderId}/process-payment for unrestricted access.
/// </summary>
[ApiController]
[Route("api/payments")]
[Authorize]
[Produces("application/json")]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;

    public PaymentsController(IMediator mediator, IUnitOfWork unitOfWork)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User ID not found in token."));

    private bool IsAdmin => User.IsInRole("Admin");

    /// <summary>
    /// Processes a mock payment for the given order.
    /// Customers can only process their own orders. Admins can process any order.
    /// Succeeds for orders under $10,000 — fails for $10,000+.
    /// </summary>
    /// <response code="200">Payment processed. Returns the PaymentTransaction ID.</response>
    /// <response code="403">Order does not belong to the current user.</response>
    /// <response code="404">Order not found.</response>
    [HttpPost("process/{orderId:guid}")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ProcessPayment(Guid orderId, CancellationToken cancellationToken)
    {
        if (!IsAdmin)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId, cancellationToken);
            if (order is null) return NotFound();
            if (order.UserId != CurrentUserId) return Forbid();
        }

        var transactionId = await _mediator.Send(new ProcessMockPaymentCommand(orderId), cancellationToken);
        return Ok(transactionId);
    }

    /// <summary>
    /// Simulates a payment scenario for Swagger testing (public, no auth required).
    /// Pass forceFailure=true to simulate a failed payment.
    /// </summary>
    /// <response code="200">Simulation result.</response>
    [HttpPost("mock-simulate")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public IActionResult MockSimulate([FromQuery] bool forceFailure = false)
    {
        var amount = forceFailure ? 10_000m : 99.99m;
        return Ok(new
        {
            Message = forceFailure
                ? $"Simulated FAILURE: amount ${amount} >= $10,000 threshold."
                : $"Simulated SUCCESS: amount ${amount} < $10,000 threshold.",
            WouldSucceed = !forceFailure,
            Amount = amount
        });
    }

    /// <summary>
    /// Returns the latest payment status for an order.
    /// Customers can only view payment status for their own orders. Admins can view any.
    /// </summary>
    /// <response code="200">Payment status details.</response>
    /// <response code="403">Order does not belong to the current user.</response>
    /// <response code="404">No payment found for this order.</response>
    [HttpGet("status/{orderId:guid}")]
    [ProducesResponseType(typeof(PaymentStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPaymentStatus(Guid orderId, CancellationToken cancellationToken)
    {
        if (!IsAdmin)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId, cancellationToken);
            if (order is null) return NotFound();
            if (order.UserId != CurrentUserId) return Forbid();
        }

        var result = await _mediator.Send(new GetPaymentStatusQuery(orderId), cancellationToken);
        return Ok(result);
    }
}
