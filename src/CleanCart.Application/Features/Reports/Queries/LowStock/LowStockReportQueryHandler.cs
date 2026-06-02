using CleanCart.Application.DTOs;
using CleanCart.Application.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Reports.Queries.LowStock;

public class LowStockReportQueryHandler : IRequestHandler<LowStockReportQuery, IEnumerable<LowStockProductDto>>
{
    private readonly IReportService _reportService;

    public LowStockReportQueryHandler(IReportService reportService) => _reportService = reportService;

    public Task<IEnumerable<LowStockProductDto>> Handle(LowStockReportQuery request, CancellationToken cancellationToken)
        => _reportService.GetLowStockReportAsync(request.Threshold, cancellationToken);
}
