using CleanCart.Application.DTOs;
using MediatR;

namespace CleanCart.Application.Features.Products.Queries.GetAllProducts;

/// <summary>
/// Query to retrieve all active products.
/// </summary>
public record GetAllProductsQuery : IRequest<IEnumerable<ProductDto>>;
