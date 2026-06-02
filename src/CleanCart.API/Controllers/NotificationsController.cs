using System.Security.Claims;
using CleanCart.Application.DTOs;
using CleanCart.Application.Features.Notifications.Commands.MarkAllRead;
using CleanCart.Application.Features.Notifications.Commands.MarkNotificationRead;
using CleanCart.Application.Features.Notifications.Queries.GetNotifications;
using CleanCart.Application.Features.Notifications.Queries.GetUnreadCount;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanCart.API.Controllers;

/// <summary>
/// In-app order status notifications for the authenticated user.
/// Notifications are created automatically when orders are placed, status changes, or payments succeed.
/// </summary>
[ApiController]
[Route("api/notifications")]
[Authorize]
[Produces("application/json")]
public class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotificationsController(IMediator mediator) => _mediator = mediator;

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User ID not found in token."));

    /// <summary>
    /// Returns the current user's notifications, newest first.
    /// Includes unread badge count in the response.
    /// </summary>
    /// <param name="page">Page number (default: 1).</param>
    /// <param name="pageSize">Items per page (default: 20, max: 50).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Paginated notification list with unread count.</response>
    [HttpGet]
    [ProducesResponseType(typeof(NotificationPageDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNotifications(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        pageSize = Math.Min(pageSize, 50);
        var result = await _mediator.Send(
            new GetNotificationsQuery(CurrentUserId, page, pageSize), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Returns the count of unread notifications — useful for a badge indicator.
    /// </summary>
    /// <response code="200">Unread notification count.</response>
    [HttpGet("unread-count")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUnreadCount(CancellationToken cancellationToken)
    {
        var count = await _mediator.Send(new GetUnreadCountQuery(CurrentUserId), cancellationToken);
        return Ok(new { unreadCount = count });
    }

    /// <summary>
    /// Marks a single notification as read.
    /// </summary>
    /// <param name="id">The notification ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="204">Marked as read.</response>
    /// <response code="404">Notification not found.</response>
    /// <response code="403">Notification belongs to a different user.</response>
    [HttpPut("{id:guid}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new MarkNotificationReadCommand(id, CurrentUserId), cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Marks all of the current user's notifications as read.
    /// </summary>
    /// <response code="204">All notifications marked as read.</response>
    [HttpPut("read-all")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
    {
        await _mediator.Send(new MarkAllReadCommand(CurrentUserId), cancellationToken);
        return NoContent();
    }
}
