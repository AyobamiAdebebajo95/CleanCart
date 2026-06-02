using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Orders.Commands.UpdateOrderStatus;

public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateOrderStatusCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{request.OrderId}' not found.");

        var history = order.UpdateStatus(request.NewStatus, request.Note);
        await _unitOfWork.Orders.AddStatusHistoryAsync(history, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
