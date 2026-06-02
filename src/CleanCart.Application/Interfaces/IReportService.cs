using CleanCart.Application.DTOs;

namespace CleanCart.Application.Interfaces;

/// <summary>
/// Read-side report service abstraction (implemented by Dapper in Infrastructure).
/// </summary>
public interface IReportService
{
    Task<IEnumerable<DailySalesDto>> GetSalesReportAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<LowStockProductDto>> GetLowStockReportAsync(int threshold = 5, CancellationToken cancellationToken = default);
}
