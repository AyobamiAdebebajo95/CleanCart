using MediatR;

namespace CleanCart.Application.Features.Products.Commands.CreateProduct;

/// <summary>Command to create a new product (admin only).</summary>
public record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    string Category = "General"
) : IRequest<Guid>;
