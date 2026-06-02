using CleanCart.Application.DTOs;
using MediatR;

namespace CleanCart.Application.Features.Orders.Queries.GetOrderStatus;

/// <summary>Returns the full status history for an order.</summary>
public record GetOrderStatusQuery(Guid OrderId) : IRequest<OrderStatusDto>;
