using MediatR;

namespace CleanCart.Application.Features.Products.Commands.UpdateProduct;

/// <summary>Command to update an existing product (admin only).</summary>
public record UpdateProductCommand(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    string Category
) : IRequest;
