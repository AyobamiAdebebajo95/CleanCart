using CleanCart.Application.DTOs;
using CleanCart.Application.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace CleanCart.Infrastructure.Reports;

/// <summary>
/// Read-side report service using Dapper for raw SQL queries.
/// Demonstrates CQRS read/write separation on the same SQL database.
/// </summary>
public class DapperReportService : IReportService
{
    private readonly string _connectionString;

    public DapperReportService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection string is not configured.");
    }

    /// <summary>
    /// Returns daily sales totals for the last 30 days.
    /// </summary>
    public async Task<IEnumerable<DailySalesDto>> GetSalesReportAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                CAST(CreatedAt AS DATE)  AS Date,
                COUNT(*)                 AS OrderCount,
                SUM(TotalAmount)         AS TotalRevenue
            FROM Orders
            WHERE CreatedAt >= DATEADD(DAY, -30, GETUTCDATE())
              AND Status NOT IN (5, 6)   -- exclude Cancelled and PaymentFailed
            GROUP BY CAST(CreatedAt AS DATE)
            ORDER BY Date DESC
            """;

        await using var connection = new SqlConnection(_connectionString);
        var rows = await connection.QueryAsync<DailySalesRaw>(sql);

        return rows.Select(r => new DailySalesDto(
            DateOnly.FromDateTime(r.Date),
            r.OrderCount,
            r.TotalRevenue));
    }

    /// <summary>
    /// Returns products with stock quantity below the given threshold.
    /// </summary>
    public async Task<IEnumerable<LowStockProductDto>> GetLowStockReportAsync(int threshold = 5, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, Name, StockQuantity, Price
            FROM Products
            WHERE StockQuantity < @Threshold
              AND IsActive = 1
            ORDER BY StockQuantity ASC
            """;

        await using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync<LowStockProductDto>(sql, new { Threshold = threshold });
    }

    private record DailySalesRaw(DateTime Date, int OrderCount, decimal TotalRevenue);
}
