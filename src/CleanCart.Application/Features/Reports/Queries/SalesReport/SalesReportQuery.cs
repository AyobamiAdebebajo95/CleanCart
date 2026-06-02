using CleanCart.Application.DTOs;
using MediatR;

namespace CleanCart.Application.Features.Reports.Queries.SalesReport;

/// <summary>Returns daily sales totals for the last 30 days (Dapper read side).</summary>
public record SalesReportQuery : IRequest<IEnumerable<DailySalesDto>>;
