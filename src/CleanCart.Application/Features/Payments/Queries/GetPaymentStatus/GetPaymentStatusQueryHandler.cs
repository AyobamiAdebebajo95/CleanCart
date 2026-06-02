using CleanCart.Application.DTOs;
using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Payments.Queries.GetPaymentStatus;

public class GetPaymentStatusQueryHandler : IRequestHandler<GetPaymentStatusQuery, PaymentStatusDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPaymentStatusQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<PaymentStatusDto> Handle(GetPaymentStatusQuery request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{request.OrderId}' not found.");

        var tx = await _unitOfWork.PaymentTransactions.GetLatestByOrderIdAsync(request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException("No payment transaction found for this order.");

        return new PaymentStatusDto(order.Id, order.OrderNumber, tx.Status, tx.Amount, tx.FailureReason, tx.ProcessedAt);
    }
}
