using MediatR;

namespace CleanCart.Application.Features.Payments.Commands.ProcessPayment;

/// <summary>
/// Processes a mock payment for the given order.
/// Returns the PaymentTransaction ID.
/// </summary>
public record ProcessMockPaymentCommand(Guid OrderId) : IRequest<Guid>;
