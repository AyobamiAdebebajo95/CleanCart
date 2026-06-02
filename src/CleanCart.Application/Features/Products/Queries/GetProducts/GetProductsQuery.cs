using CleanCart.Application.Common.Models;
using CleanCart.Application.DTOs;
using MediatR;

namespace CleanCart.Application.Features.Products.Queries.GetProducts;

/// <summary>
/// Paginated, filtered product listing query.
/// </summary>
public record GetProductsQuery(
    int Page = 1,
    int PageSize = 10,
    string? Category = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    string? Search = null
) : IRequest<PagedResult<ProductDto>>;
