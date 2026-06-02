using CleanCart.Domain.Enums;

namespace CleanCart.Application.DTOs;

/// <summary>DTO for payment status queries.</summary>
public record PaymentStatusDto(
    Guid OrderId,
    string OrderNumber,
    PaymentStatus Status,
    decimal Amount,
    string? FailureReason,
    DateTime ProcessedAt
);
