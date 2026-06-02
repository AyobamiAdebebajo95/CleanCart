using CleanCart.Application.DTOs;
using MediatR;

namespace CleanCart.Application.Features.Payments.Queries.GetPaymentStatus;

/// <summary>Returns the latest payment status for an order.</summary>
public record GetPaymentStatusQuery(Guid OrderId) : IRequest<PaymentStatusDto>;
