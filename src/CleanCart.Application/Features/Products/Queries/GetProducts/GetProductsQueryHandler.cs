using AutoMapper;
using CleanCart.Application.Common.Models;
using CleanCart.Application.DTOs;
using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Products.Queries.GetProducts;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PagedResult<ProductDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetProductsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var all = await _unitOfWork.Products.GetAllAsync(cancellationToken);

        var filtered = all.Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(request.Category))
            filtered = filtered.Where(p => p.Category.Equals(request.Category, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(request.Search))
            filtered = filtered.Where(p => p.Name.Contains(request.Search, StringComparison.OrdinalIgnoreCase)
                                        || p.Description.Contains(request.Search, StringComparison.OrdinalIgnoreCase));

        if (request.MinPrice.HasValue)
            filtered = filtered.Where(p => p.Price >= request.MinPrice.Value);

        if (request.MaxPrice.HasValue)
            filtered = filtered.Where(p => p.Price <= request.MaxPrice.Value);

        var list = filtered.ToList();
        var totalCount = list.Count;
        var items = list
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        return new PagedResult<ProductDto>
        {
            Items = _mapper.Map<List<ProductDto>>(items),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
