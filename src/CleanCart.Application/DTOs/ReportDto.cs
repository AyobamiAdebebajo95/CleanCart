namespace CleanCart.Application.DTOs;

/// <summary>DTO for a single day's sales figure.</summary>
public record DailySalesDto(DateOnly Date, int OrderCount, decimal TotalRevenue);

/// <summary>DTO for a low-stock product alert.</summary>
public record LowStockProductDto(Guid Id, string Name, int StockQuantity, decimal Price);
