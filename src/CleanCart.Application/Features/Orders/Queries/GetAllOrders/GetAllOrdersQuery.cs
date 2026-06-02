using CleanCart.Application.DTOs;
using MediatR;

namespace CleanCart.Application.Features.Orders.Queries.GetAllOrders;

/// <summary>Admin query to list all orders.</summary>
public record GetAllOrdersQuery : IRequest<IEnumerable<OrderDto>>;
