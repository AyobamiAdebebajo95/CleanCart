using CleanCart.Application.Interfaces;
using CleanCart.Domain.Entities;
using CleanCart.Domain.Enums;
using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Orders.Commands.PlaceOrder;

public class PlaceOrderCommandHandler : IRequestHandler<PlaceOrderCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPaymentGateway _paymentGateway;

    public PlaceOrderCommandHandler(IUnitOfWork unitOfWork, IPaymentGateway paymentGateway)
    {
        _unitOfWork = unitOfWork;
        _paymentGateway = paymentGateway;
    }

    public async Task<Guid> Handle(PlaceOrderCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        var cart = await _unitOfWork.Carts.GetByUserIdAsync(request.UserId, cancellationToken);
        if (cart is null || !cart.Items.Any())
            throw new InvalidOperationException("Cart is empty. Add items before placing an order.");

        // Build the order from cart items
        var order = new Order(request.UserId, user.Email, request.ShippingAddress);

        foreach (var cartItem in cart.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(cartItem.ProductId, cancellationToken)
                ?? throw new KeyNotFoundException($"Product '{cartItem.ProductId}' not found.");

            product.ReduceStock(cartItem.Quantity);
            order.AddItem(product, cartItem.Quantity);
        }

        await _unitOfWork.Orders.AddAsync(order, cancellationToken);

        // Clear cart and explicitly remove items from DbContext
        var removedItems = cart.Clear();
        foreach (var item in removedItems)
            _unitOfWork.Carts.RemoveCartItem(item);

        // Auto-process payment immediately after placing the order
        var paymentRequest = new PaymentRequest(order.Id, user.Email, order.TotalAmount);
        var paymentResult = await _paymentGateway.ProcessPaymentAsync(paymentRequest, cancellationToken);

        PaymentTransaction transaction;
        if (paymentResult.IsSuccess)
        {
            transaction = new PaymentTransaction(order.Id, order.TotalAmount, PaymentStatus.Success);
            order.UpdateStatus(OrderStatus.Paid, "Payment auto-processed successfully on order placement.");
        }
        else
        {
            transaction = new PaymentTransaction(order.Id, order.TotalAmount, PaymentStatus.Failed, paymentResult.FailureReason);
            order.UpdateStatus(OrderStatus.PaymentFailed, paymentResult.FailureReason);
        }

        await _unitOfWork.PaymentTransactions.AddAsync(transaction, cancellationToken);

        // Save everything in one transaction: order, cart clear, payment
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return order.Id;
    }
}
