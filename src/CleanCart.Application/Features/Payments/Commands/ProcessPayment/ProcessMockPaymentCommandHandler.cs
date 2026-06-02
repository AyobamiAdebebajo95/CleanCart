using CleanCart.Application.Interfaces;
using CleanCart.Domain.Entities;
using CleanCart.Domain.Enums;
using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Payments.Commands.ProcessPayment;

public class ProcessMockPaymentCommandHandler : IRequestHandler<ProcessMockPaymentCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPaymentGateway _paymentGateway;

    public ProcessMockPaymentCommandHandler(IUnitOfWork unitOfWork, IPaymentGateway paymentGateway)
    {
        _unitOfWork = unitOfWork;
        _paymentGateway = paymentGateway;
    }

    public async Task<Guid> Handle(ProcessMockPaymentCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{request.OrderId}' not found.");

        var paymentRequest = new PaymentRequest(order.Id, order.CustomerEmail, order.TotalAmount);
        var result = await _paymentGateway.ProcessPaymentAsync(paymentRequest, cancellationToken);

        PaymentTransaction transaction;
        if (result.IsSuccess)
        {
            transaction = new PaymentTransaction(order.Id, order.TotalAmount, PaymentStatus.Success);
            var history = order.UpdateStatus(OrderStatus.Paid, "Payment processed successfully.");
            await _unitOfWork.Orders.AddStatusHistoryAsync(history, cancellationToken);
        }
        else
        {
            transaction = new PaymentTransaction(order.Id, order.TotalAmount, PaymentStatus.Failed, result.FailureReason);
            var history = order.UpdateStatus(OrderStatus.PaymentFailed, result.FailureReason);
            await _unitOfWork.Orders.AddStatusHistoryAsync(history, cancellationToken);
        }

        await _unitOfWork.PaymentTransactions.AddAsync(transaction, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return transaction.Id;
    }
}
