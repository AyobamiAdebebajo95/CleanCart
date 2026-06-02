using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Cart.Commands.UpdateCartItem;

public class UpdateCartItemQuantityCommandHandler : IRequestHandler<UpdateCartItemQuantityCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCartItemQuantityCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task Handle(UpdateCartItemQuantityCommand request, CancellationToken cancellationToken)
    {
        var cart = await _unitOfWork.Carts.GetByUserIdAsync(request.UserId, cancellationToken)
            ?? throw new KeyNotFoundException("Cart not found.");

        var item = cart.Items.FirstOrDefault(i => i.Id == request.CartItemId)
            ?? throw new KeyNotFoundException($"Cart item '{request.CartItemId}' not found.");

        var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId, cancellationToken)
            ?? throw new KeyNotFoundException("Product not found.");

        if (request.NewQuantity > product.StockQuantity)
            throw new InvalidOperationException($"Only {product.StockQuantity} units available.");

        cart.UpdateItemQuantity(request.CartItemId, request.NewQuantity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
