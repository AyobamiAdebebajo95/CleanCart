using CleanCart.Domain.Interfaces;
using MediatR;
using CartEntity = CleanCart.Domain.Entities.Cart;

namespace CleanCart.Application.Features.Cart.Commands.AddToCart;

public class AddToCartCommandHandler : IRequestHandler<AddToCartCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public AddToCartCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.ProductId, cancellationToken)
            ?? throw new KeyNotFoundException($"Product '{request.ProductId}' not found.");

        if (!product.IsActive)
            throw new InvalidOperationException("Product is not available.");

        if (request.Quantity > product.StockQuantity)
            throw new InvalidOperationException($"Only {product.StockQuantity} units available.");

        var cart = await _unitOfWork.Carts.GetByUserIdAsync(request.UserId, cancellationToken);
        if (cart is null)
        {
            cart = new CartEntity(request.UserId);
            await _unitOfWork.Carts.AddAsync(cart, cancellationToken);
        }

        var newItem = cart.AddItem(product.Id, product.Name, product.Price, request.Quantity);

        // Explicitly add new CartItem to DbContext — EF doesn't detect additions to backing-field collections
        if (newItem is not null)
            await _unitOfWork.Carts.AddCartItemAsync(newItem, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
