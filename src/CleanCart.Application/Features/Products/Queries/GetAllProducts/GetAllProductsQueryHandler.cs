using AutoMapper;
using CleanCart.Application.DTOs;
using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Products.Queries.GetAllProducts;

/// <summary>
/// Handles <see cref="GetAllProductsQuery"/> by fetching all products and mapping to DTOs.
/// </summary>
public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, IEnumerable<ProductDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllProductsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProductDto>> Handle(
        GetAllProductsQuery request,
        CancellationToken cancellationToken)
    {
        var products = await _unitOfWork.Products.GetAllAsync(cancellationToken);
        return _mapper.Map<IEnumerable<ProductDto>>(products);
    }
}
