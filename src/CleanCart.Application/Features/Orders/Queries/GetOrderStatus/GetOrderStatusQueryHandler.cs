using CleanCart.Application.DTOs;
using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Orders.Queries.GetOrderStatus;

public class GetOrderStatusQueryHandler : IRequestHandler<GetOrderStatusQuery, OrderStatusDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetOrderStatusQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<OrderStatusDto> Handle(GetOrderStatusQuery request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{request.OrderId}' not found.");

        var history = order.StatusHistory
            .OrderBy(h => h.ChangedAt)
            .Select(h => new OrderStatusHistoryDto(h.Status, h.Note, h.ChangedAt))
            .ToList();

        return new OrderStatusDto(
            order.Id,
            order.OrderNumber,
            order.Status,
            history,
            order.UpdatedAt ?? order.CreatedAt
        );
    }
}
