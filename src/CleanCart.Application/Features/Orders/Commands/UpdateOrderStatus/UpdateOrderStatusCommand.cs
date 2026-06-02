using CleanCart.Domain.Enums;
using MediatR;

namespace CleanCart.Application.Features.Orders.Commands.UpdateOrderStatus;

/// <summary>Admin command to transition an order to a new status.</summary>
public record UpdateOrderStatusCommand(Guid OrderId, OrderStatus NewStatus, string? Note = null) : IRequest;
