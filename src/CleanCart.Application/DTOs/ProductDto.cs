namespace CleanCart.Application.DTOs;

/// <summary>
/// Data transfer object for product read operations.
/// </summary>
public record ProductDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
