using CleanCart.Application.DTOs;
using MediatR;

namespace CleanCart.Application.Features.Products.Queries.GetProductById;

/// <summary>
/// Query to retrieve a single product by its identifier.
/// </summary>
public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;
