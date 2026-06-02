namespace CleanCart.Application.DTOs;

/// <summary>DTO representing the current state of a user's cart.</summary>
public record CartDto(
    Guid Id,
    Guid UserId,
    IReadOnlyList<CartItemDto> Items,
    decimal TotalAmount
);

/// <summary>DTO for a single cart line item.</summary>
public record CartItemDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal
);
