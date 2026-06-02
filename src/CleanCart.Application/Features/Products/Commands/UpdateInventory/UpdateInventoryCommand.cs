using MediatR;

namespace CleanCart.Application.Features.Products.Commands.UpdateInventory;

/// <summary>Command to patch stock quantity for a product (admin only).</summary>
public record UpdateInventoryCommand(Guid ProductId, int NewStockQuantity) : IRequest;
