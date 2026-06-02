using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Cart.Commands.RemoveFromCart;

public class RemoveFromCartCommandHandler : IRequestHandler<RemoveFromCartCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public RemoveFromCartCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task Handle(RemoveFromCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await _unitOfWork.Carts.GetByUserIdAsync(request.UserId, cancellationToken)
            ?? throw new KeyNotFoundException("Cart not found.");

        var removedItem = cart.RemoveItem(request.CartItemId);
        _unitOfWork.Carts.RemoveCartItem(removedItem);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
