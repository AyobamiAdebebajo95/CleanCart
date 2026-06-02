using CleanCart.Application.DTOs;
using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Cart.Queries.GetCart;

public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartDto?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCartQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<CartDto?> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await _unitOfWork.Carts.GetByUserIdAsync(request.UserId, cancellationToken);
        if (cart is null) return null;

        var items = cart.Items.Select(i => new CartItemDto(
            i.Id, i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.UnitPrice * i.Quantity
        )).ToList();

        return new CartDto(cart.Id, cart.UserId, items, cart.TotalAmount);
    }
}
