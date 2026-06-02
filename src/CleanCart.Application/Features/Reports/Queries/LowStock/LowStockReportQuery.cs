using CleanCart.Application.DTOs;
using MediatR;

namespace CleanCart.Application.Features.Reports.Queries.LowStock;

/// <summary>Returns products with stock quantity below the threshold (default 5).</summary>
public record LowStockReportQuery(int Threshold = 5) : IRequest<IEnumerable<LowStockProductDto>>;
