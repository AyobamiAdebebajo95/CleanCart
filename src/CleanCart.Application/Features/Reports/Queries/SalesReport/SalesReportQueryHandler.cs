using CleanCart.Application.DTOs;
using CleanCart.Application.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Reports.Queries.SalesReport;

public class SalesReportQueryHandler : IRequestHandler<SalesReportQuery, IEnumerable<DailySalesDto>>
{
    private readonly IReportService _reportService;

    public SalesReportQueryHandler(IReportService reportService) => _reportService = reportService;

    public Task<IEnumerable<DailySalesDto>> Handle(SalesReportQuery request, CancellationToken cancellationToken)
        => _reportService.GetSalesReportAsync(cancellationToken);
}
