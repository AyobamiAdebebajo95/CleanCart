using CleanCart.Application.DTOs;
using MediatR;

namespace CleanCart.Application.Features.Orders.Queries.GetOrderById;

/// <summary>
/// Query to retrieve a single order by its identifier.
/// </summary>
public record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto?>;
